using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IOrderRepository _orderRepo;
        private readonly IMapper _mapper;

        public RoleController(
            RoleManager<AppRole> roleManager,
            UserManager<AppUser> userManager,
            IOrderRepository orderRepo,
            IMapper mapper)
        {
            _mapper = mapper;
            _roleManager = roleManager;
            _userManager = userManager;
            _orderRepo = orderRepo;
        }

        // ROL LİSTESİ VE YENİ ROL OLUŞTURMA SAYFASI
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var roleItems = new List<RoleItemViewModel>();

            foreach (var role in roles)
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);

                // AUTOMAPPER: AppRole -> RoleItemViewModel
                var item = _mapper.Map<RoleItemViewModel>(role);
                item.UserCount = usersInRole.Count;
                roleItems.Add(item);
            }

            return View(new RoleManagementPageViewModel
            {
                Roles = roleItems,
                NewRole = new CreateRoleViewModel()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen geçerli bir rol adı giriniz.";
                return RedirectToAction(nameof(Index));
            }

            var roleName = model.Name.Trim();
            if (await _roleManager.RoleExistsAsync(roleName))
            {
                TempData["Error"] = $"'{roleName}' adında bir rol zaten tanımlı.";
                return RedirectToAction(nameof(Index));
            }

            // AUTOMAPPER: CreateRoleViewModel -> AppRole
            var newRole = _mapper.Map<AppRole>(model);
            newRole.Name = roleName;
            newRole.Description = model.Description?.Trim();
            var result = await _roleManager.CreateAsync(newRole);

            TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
                ? $"'{roleName}' rolü başarıyla oluşturuldu."
                : "Rol oluşturulurken hata oluştu.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null)
            {
                TempData["Error"] = "Rol bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            if (role.Name == "Admin" || role.Name == "Customer" || role.Name == "Manager")
            {
                TempData["Error"] = "Temel sistem rolleri (Admin, Manager, Customer) silinemez.";
                return RedirectToAction(nameof(Index));
            }

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            if (usersInRole.Any())
            {
                TempData["Error"] = $"Bu role atanmış {usersInRole.Count} kullanıcı bulunduğu için önce kullanıcıların rolünü kaldırınız.";
                return RedirectToAction(nameof(Index));
            }

            await _roleManager.DeleteAsync(role);
            TempData["Success"] = $"'{role.Name}' rolü başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        // KULLANICI LİSTESİ VE YETKİ YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.OrderByDescending(u => u.CreatedDate).ToListAsync();
            var list = new List<UserWithRolesViewModel>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                var orderCount = await _orderRepo.CountAsync(o => o.AppUserId == u.Id);

                // AUTOMAPPER: AppUser -> UserWithRolesViewModel
                var vm = _mapper.Map<UserWithRolesViewModel>(u);
                vm.OrderCount = orderCount;
                vm.Roles = roles.ToList();
                list.Add(vm);
            }

            return View(list);
        }

        // KULLANICIYA ROL ATAMA / KALDIRMA SAYFASI
        [HttpGet]
        public async Task<IActionResult> AssignRole(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return RedirectToAction(nameof(Users));
            }

            var allRoles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new UserRoleAssignViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                RoleAssignments = allRoles.Select(r =>
                {
                    // AUTOMAPPER: AppRole -> RoleAssignItemViewModel
                    var item = _mapper.Map<RoleAssignItemViewModel>(r);
                    item.IsAssigned = userRoles.Contains(r.Name!);
                    return item;
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(UserRoleAssignViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                return RedirectToAction(nameof(Users));
            }

            var currentUserId = _userManager.GetUserId(User);
            var existingRoles = await _userManager.GetRolesAsync(user);

            foreach (var item in model.RoleAssignments)
            {
                // Kendi Admin yetkisini yanlışlıkla kaldırmasını engelle
                if (user.Id == currentUserId && item.RoleName == "Admin" && !item.IsAssigned)
                {
                    TempData["Error"] = "Güvenlik nedeniyle kendi hesabınızdan Admin yetkisini kaldıramazsınız.";
                    continue;
                }

                if (item.IsAssigned && !existingRoles.Contains(item.RoleName))
                {
                    await _userManager.AddToRoleAsync(user, item.RoleName);
                }
                else if (!item.IsAssigned && existingRoles.Contains(item.RoleName))
                {
                    await _userManager.RemoveFromRoleAsync(user, item.RoleName);
                }
            }

            // Hiç rolü kalmadıysa varsayılan Customer rolünü ata
            var finalRoles = await _userManager.GetRolesAsync(user);
            if (!finalRoles.Any())
            {
                await _userManager.AddToRoleAsync(user, "Customer");
            }

            TempData["Success"] = $"{user.FullName} kullanıcısının rol yetkileri güncellendi.";
            return RedirectToAction(nameof(Users));
        }

        // AJAX İLE KULLANICI AKTİF/PASİF DURUM GÜNCELLEME
        [HttpPost]
        public async Task<IActionResult> ToggleUserActive(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                return Json(new { success = false, message = "Kendi hesabınızı pasife alamazsınız." });
            }

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            return Json(new
            {
                success = true,
                isActive = user.IsActive,
                statusText = user.IsActive ? "Aktif" : "Pasif"
            });
        }
    }
}
