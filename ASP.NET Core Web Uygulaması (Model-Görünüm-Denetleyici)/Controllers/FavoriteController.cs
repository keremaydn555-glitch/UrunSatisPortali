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
        private readonly UserManager<AppUser> _userManager;

        public FavoriteController(IFavoriteRepository favoriteRepo, UserManager<AppUser> userManager)
        {
            _favoriteRepo = favoriteRepo;
            _userManager = userManager;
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
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, requireLogin = true, message = "Favorilere eklemek için giriş yapmalısınız." });
            }

            var existing = await _favoriteRepo.FirstOrDefaultAsync(f => f.AppUserId == userId && f.ProductId == productId);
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
                    AppUserId = userId,
                    ProductId = productId,
                    CreatedDate = DateTime.Now
                });
                isFavorite = true;
            }

            await _favoriteRepo.SaveAsync();
            var count = await _favoriteRepo.CountAsync(f => f.AppUserId == userId);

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
