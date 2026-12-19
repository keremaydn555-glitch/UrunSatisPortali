using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Hubs;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly IProductReviewRepository _reviewRepo;
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<OrderHub> _hubContext;
        private readonly IMapper _mapper;

        public ProductController(
            IProductRepository productRepo,
            IProductReviewRepository reviewRepo,
            IFavoriteRepository favoriteRepo,
            IOrderRepository orderRepo,
            UserManager<AppUser> userManager,
            IHubContext<OrderHub> hubContext,
            IMapper mapper)
        {
            _mapper = mapper;
            _productRepo = productRepo;
            _reviewRepo = reviewRepo;
            _favoriteRepo = favoriteRepo;
            _orderRepo = orderRepo;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productRepo.Query()
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound();
            }

            product.ViewCount++;
            _productRepo.Update(product);
            await _productRepo.SaveAsync();

            var relatedProducts = await _productRepo.Query()
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id && p.IsActive)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.Id)
                .Take(4)
                .ToListAsync();

            bool isFavorite = false;
            bool hasPurchased = false;

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    isFavorite = await _favoriteRepo.AnyAsync(f => f.AppUserId == userId && f.ProductId == id);
                    hasPurchased = await _orderRepo.Query()
                        .Include(o => o.OrderItems)
                        .AnyAsync(o => o.AppUserId == userId && o.OrderItems.Any(oi => oi.ProductId == id));
                }
            }

            var approvedReviews = product.Reviews
                .Where(r => r.IsApproved)
                .OrderByDescending(r => r.CreatedDate)
                .ToList();

            var model = new ProductDetailViewModel
            {
                Product = product,
                RelatedProducts = relatedProducts,
                Reviews = approvedReviews,
                IsFavorite = isFavorite,
                HasPurchased = hasPurchased,
                NewReview = new ReviewInputViewModel { ProductId = product.Id, Rating = 5 }
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ReviewInputViewModel model)
        {
            var product = await _productRepo.GetByIdAsync(model.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen geçerli bir puan ve en az 5 karakterli bir yorum giriniz.";
                return RedirectToAction(nameof(Details), new { id = model.ProductId });
            }

            var user = await _userManager.GetUserAsync(User);
            // AUTOMAPPER: ReviewInputViewModel -> ProductReview
            var review = _mapper.Map<ProductReview>(model);
            review.AppUserId = user?.Id;
            review.UserFullName = user?.FullName ?? User.Identity?.Name ?? "Üye Müşteri";

            await _reviewRepo.AddAsync(review);
            await _reviewRepo.SaveAsync();

            // SignalR ile Yönetici Paneline Canlı Yorum Bildirimi Gönder
            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveAdminActivity", new
            {
                type = "review",
                title = "Yeni Ürün Değerlendirmesi",
                message = $"{review.UserFullName}, '{product.Name}' ürününe {review.Rating} yıldız verdi.",
                time = DateTime.Now.ToString("HH:mm:ss")
            });

            TempData["Success"] = "Değerlendirmeniz başarıyla yayınlandı. Teşekkür ederiz!";
            return RedirectToAction(nameof(Details), new { id = model.ProductId });
        }

        // AJAX CANLI ARAMA ÖNERİLERİ (ÜST MENÜ)
        [HttpGet]
        public async Task<IActionResult> QuickSearch(string? term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            {
                return Json(Array.Empty<object>());
            }

            var q = term.Trim();
            var items = await _productRepo.Query()
                .Include(p => p.Category)
                .Where(p => p.IsActive && (p.Name.Contains(q) || (p.Brand != null && p.Brand.Contains(q))))
                .OrderByDescending(p => p.IsFeatured)
                .Take(6)
                .Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    brand = p.Brand ?? "",
                    category = p.Category != null ? p.Category.CategoryName : "",
                    price = p.Price.ToString("C2"),
                    imageUrl = p.ImageUrl ?? "/images/products/macbook-pro.jpg"
                })
                .ToListAsync();

            return Json(items);
        }
    }
}
