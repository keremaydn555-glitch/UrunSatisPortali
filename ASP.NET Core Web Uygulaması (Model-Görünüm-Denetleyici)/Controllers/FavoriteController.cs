using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly IProductRepository _productRepo;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public FavoriteController(
            IFavoriteRepository favoriteRepo,
            IProductRepository productRepo,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _favoriteRepo = favoriteRepo;
            _productRepo = productRepo;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var favorites = await _favoriteRepo.Query()
                .Include(f => f.Product)
                .ThenInclude(p => p!.Category)
                .Include(f => f.Product)
                .ThenInclude(p => p!.Reviews)
                .Where(f => f.AppUserId == userId && f.Product != null && f.Product.IsActive)
                .OrderByDescending(f => f.CreatedDate)
                .ToListAsync();

            return View(favorites);
        }

        // AJAX İLE FAVORİLERE EKLE / ÇIKAR
        [HttpPost]
        public async Task<IActionResult> Toggle(int productId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                await _signInManager.SignOutAsync();
                return Json(new { success = false, requireLogin = true, message = "Oturumunuzun süresi dolmuş, lütfen tekrar giriş yapınız." });
            }

            if (!await _productRepo.AnyAsync(p => p.Id == productId))
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            var existing = await _favoriteRepo.FirstOrDefaultAsync(f => f.AppUserId == user.Id && f.ProductId == productId);
            bool isFavorite;

            if (existing != null)
            {
                _favoriteRepo.Remove(existing);
                isFavorite = false;
            }
            else
            {
                await _favoriteRepo.AddAsync(new Favorite
                {
                    AppUserId = user.Id,
                    ProductId = productId,
                    CreatedDate = DateTime.Now
                });
                isFavorite = true;
            }

            try
            {
                await _favoriteRepo.SaveAsync();
            }
            catch (DbUpdateException)
            {
                isFavorite = await _favoriteRepo.IsFavoriteAsync(user.Id, productId);
            }

            var count = await _favoriteRepo.CountAsync(f => f.AppUserId == user.Id);

            return Json(new
            {
                success = true,
                isFavorite,
                favoriteCount = count,
                message = isFavorite ? "Ürün favorilerinize eklendi." : "Ürün favorilerinizden çıkarıldı."
            });
        }
    }
}
