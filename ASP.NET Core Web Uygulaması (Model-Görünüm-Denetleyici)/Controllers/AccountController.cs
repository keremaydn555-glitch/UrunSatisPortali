using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using UrunSatisPortali.Hubs;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IOrderRepository _orderRepo;
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly IProductReviewRepository _reviewRepo;
        private readonly IHubContext<OrderHub> _hubContext;
        private readonly IMapper _mapper;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IOrderRepository orderRepo,
            IFavoriteRepository favoriteRepo,
            IProductReviewRepository reviewRepo,
            IHubContext<OrderHub> hubContext,
            IMapper mapper)
        {
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = signInManager;
            _orderRepo = orderRepo;
            _favoriteRepo = favoriteRepo;
            _reviewRepo = reviewRepo;
            _hubContext = hubContext;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "E-posta adresi veya şifre hatalı.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Hesabınız pasif durumdadır. Lütfen yönetici ile iletişime geçiniz.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                isPersistent: model.RememberMe,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "E-posta adresi veya şifre hatalı.");
                return View(model);
            }

            TempData["Success"] = $"Tekrar hoş geldiniz, {user.FullName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            if (await _userManager.IsInRoleAsync(user, "Admin") || await _userManager.IsInRoleAsync(user, "Manager"))
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Bu e-posta adresi ile kayıtlı bir üye zaten mevcut.");
                return View(model);
            }

            // AUTOMAPPER: RegisterViewModel -> AppUser
            var user = _mapper.Map<AppUser>(model);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Customer");
            await _signInManager.SignInAsync(user, isPersistent: true);

            // SignalR ile Yönetici Paneline Canlı Yeni Üye Bildirimi Gönder
            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveAdminActivity", new
            {
                type = "user",
                title = "Yeni Üye Kaydı",
                message = $"{user.FullName} ({user.Email}) mağazaya üye oldu.",
                time = DateTime.Now.ToString("HH:mm:ss")
            });

            TempData["Success"] = "Üyeliğiniz başarıyla oluşturuldu! HOSGELDIN10 kupon koduyla %10 indirim kazanabilirsiniz.";
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var roles = await _userManager.GetRolesAsync(user);

            // AUTOMAPPER: AppUser -> ProfileViewModel
            var model = _mapper.Map<ProfileViewModel>(user);
            model.OrderCount = await _orderRepo.CountAsync(o => o.AppUserId == user.Id);
            model.FavoriteCount = await _favoriteRepo.CountAsync(f => f.AppUserId == user.Id);
            model.ReviewCount = await _reviewRepo.CountAsync(r => r.AppUserId == user.Id);
            model.Roles = roles.ToList();

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (!ModelState.IsValid)
            {
                model.Email = user.Email ?? string.Empty;
                model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                return View(model);
            }

            // AUTOMAPPER: ProfileViewModel -> mevcut AppUser (Ad, Telefon, Şehir, Adres)
            _mapper.Map(model, user);

            await _userManager.UpdateAsync(user);

            if (!string.IsNullOrWhiteSpace(model.CurrentPassword) && !string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var passResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (!passResult.Succeeded)
                {
                    foreach (var err in passResult.Errors)
                    {
                        ModelState.AddModelError(string.Empty, err.Description);
                    }
                    model.Email = user.Email ?? string.Empty;
                    model.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                    return View(model);
                }
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["Success"] = "Profil bilgileriniz başarıyla güncellendi.";
            return RedirectToAction(nameof(Profile));
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            TempData["Info"] = "Oturumunuz güvenli bir şekilde kapatıldı.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
