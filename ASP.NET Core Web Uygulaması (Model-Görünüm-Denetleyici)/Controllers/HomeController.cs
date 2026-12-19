using System.Diagnostics;
using ASP.NET_Core_Web_Uygulaması__Model_Görünüm_Denetleyici_.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly UserManager<AppUser> _userManager;

        public HomeController(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo,
            ICouponRepository couponRepo,
            IFavoriteRepository favoriteRepo,
            UserManager<AppUser> userManager)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _couponRepo = couponRepo;
            _favoriteRepo = favoriteRepo;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(
            int? categoryId,
            string? search,
            string sortBy = "newest",
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool onlyInStock = false)
        {
            var categories = await _categoryRepo.Query()
                .Include(c => c.Products)
                .Where(c => c.IsActive)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            var baseQuery = _productRepo.Query()
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

            var featuredProducts = await baseQuery
                .Where(p => p.IsFeatured)
                .OrderByDescending(p => p.Id)
                .Take(4)
                .ToListAsync();

            var filteredQuery = baseQuery;

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                filteredQuery = filteredQuery.Where(p =>
                    p.Name.Contains(term) ||
                    (p.Brand != null && p.Brand.Contains(term)) ||
                    (p.ShortDescription != null && p.ShortDescription.Contains(term)) ||
                    (p.Description != null && p.Description.Contains(term)));
            }

            if (minPrice.HasValue)
            {
                filteredQuery = filteredQuery.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                filteredQuery = filteredQuery.Where(p => p.Price <= maxPrice.Value);
            }

            if (onlyInStock)
            {
                filteredQuery = filteredQuery.Where(p => p.Stock > 0);
            }

            filteredQuery = sortBy switch
            {
                "price_asc" => filteredQuery.OrderBy(p => p.Price),
                "price_desc" => filteredQuery.OrderByDescending(p => p.Price),
                "popular" => filteredQuery.OrderByDescending(p => p.ViewCount).ThenByDescending(p => p.Id),
                "discount" => filteredQuery.OrderByDescending(p => p.OldPrice.HasValue ? (p.OldPrice.Value - p.Price) : 0),
                _ => filteredQuery.OrderByDescending(p => p.Id)
            };

            var products = await filteredQuery.ToListAsync();

            var activeCoupons = await _couponRepo.Query()
                .Where(c => c.IsActive && c.ExpiryDate >= DateTime.Now)
                .OrderByDescending(c => c.DiscountPercent)
                .ToListAsync();

            var favIds = new HashSet<int>();
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    var favList = await _favoriteRepo.Query()
                        .Where(f => f.AppUserId == userId)
                        .Select(f => f.ProductId)
                        .ToListAsync();
                    favIds = favList.ToHashSet();
                }
            }

            var model = new HomeIndexViewModel
            {
                Products = products,
                FeaturedProducts = featuredProducts,
                Categories = categories,
                ActiveCoupons = activeCoupons,
                FavoriteProductIds = favIds,
                SelectedCategoryId = categoryId,
                SearchTerm = search,
                SortBy = sortBy,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                OnlyInStock = onlyInStock,
                TotalProductCount = products.Count
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
