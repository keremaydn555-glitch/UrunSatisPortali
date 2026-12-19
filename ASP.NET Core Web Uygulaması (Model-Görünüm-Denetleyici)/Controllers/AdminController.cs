using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Hubs;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class AdminController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderItemRepository _orderItemRepo;
        private readonly IProductReviewRepository _reviewRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<OrderHub> _hubContext;
        private readonly IMapper _mapper;

        public AdminController(
            IProductRepository productRepo,
            ICategoryRepository categoryRepo,
            IOrderRepository orderRepo,
            IOrderItemRepository orderItemRepo,
            IProductReviewRepository reviewRepo,
            ICouponRepository couponRepo,
            UserManager<AppUser> userManager,
            IWebHostEnvironment env,
            IHubContext<OrderHub> hubContext,
            IMapper mapper)
        {
            _mapper = mapper;
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _orderRepo = orderRepo;
            _orderItemRepo = orderItemRepo;
            _reviewRepo = reviewRepo;
            _couponRepo = couponRepo;
            _userManager = userManager;
            _env = env;
            _hubContext = hubContext;
        }

        // YÖNETİM PANELİ ANA DASHBOARD
        public async Task<IActionResult> Index()
        {
            var orders = await _orderRepo.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var products = await _productRepo.Query()
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var categories = await _categoryRepo.Query()
                .Include(c => c.Products)
                .ToListAsync();

            var recentReviews = await _reviewRepo.Query()
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedDate)
                .Take(5)
                .ToListAsync();

            var now = DateTime.Now;
            var validOrders = orders.Where(o => o.Status != "İptal Edildi").ToList();

            var catStats = categories.Select(cat =>
            {
                var catProductIds = cat.Products.Select(p => p.Id).ToHashSet();
                var soldItems = validOrders
                    .SelectMany(o => o.OrderItems)
                    .Where(oi => catProductIds.Contains(oi.ProductId))
                    .ToList();

                return new CategorySalesStatViewModel
                {
                    CategoryName = cat.CategoryName,
                    ProductCount = cat.Products.Count,
                    SoldQuantity = soldItems.Sum(i => i.Quantity),
                    Revenue = soldItems.Sum(i => i.Quantity * i.UnitPrice)
                };
            }).OrderByDescending(c => c.Revenue).ToList();

            var model = new AdminDashboardViewModel
            {
                CategoryCount = categories.Count,
                ProductCount = products.Count,
                OrderCount = orders.Count,
                UserCount = await _userManager.Users.CountAsync(),
                PendingOrderCount = orders.Count(o => o.Status == "Beklemede" || o.Status == "Hazırlanıyor"),
                LowStockCount = products.Count(p => p.Stock <= 5),
                TotalRevenue = validOrders.Sum(o => o.TotalAmount),
                MonthlySales = validOrders
                    .Where(o => o.OrderDate.Month == now.Month && o.OrderDate.Year == now.Year)
                    .Sum(o => o.TotalAmount),
                TodaySales = validOrders
                    .Where(o => o.OrderDate.Date == now.Date)
                    .Sum(o => o.TotalAmount),
                Products = products,
                LowStockProducts = products.Where(p => p.Stock <= 5).OrderBy(p => p.Stock).ToList(),
                Orders = orders.Take(10).ToList(),
                RecentReviews = recentReviews,
                CategorySalesStats = catStats
            };

            return View(model);
        }

        // ÜRÜN YÖNETİMİ LİSTE SAYFASI
        [HttpGet]
        public async Task<IActionResult> Products(int? categoryId, string? search)
        {
            ViewBag.Categories = await _categoryRepo.GetAllAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchTerm = search;

            var query = _productRepo.Query().Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var q = search.Trim();
                query = query.Where(p => p.Name.Contains(q) || (p.Brand != null && p.Brand.Contains(q)) || (p.SKU != null && p.SKU.Contains(q)));
            }

            var products = await query.OrderByDescending(p => p.Id).ToListAsync();
            return View(products);
        }

        private async Task<string?> SaveUploadedImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".svg", ".gif" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"prd_{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return $"/uploads/products/{fileName}";
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
            return View(new ProductFormViewModel
            {
                IsActive = true,
                Stock = 10,
                SKU = $"USP-{Random.Shared.Next(100, 999)}"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "Id", "CategoryName", model.CategoryId);
                return View(model);
            }

            var uploadedPath = await SaveUploadedImageAsync(model.ImageFile);
            var finalImageUrl = uploadedPath
                                ?? (!string.IsNullOrWhiteSpace(model.ImageUrl) ? model.ImageUrl.Trim() : "/images/products/macbook-pro.jpg");

            // AUTOMAPPER: ProductFormViewModel -> Product
            var product = _mapper.Map<Product>(model);
            product.ImageUrl = finalImageUrl;
            product.CreatedDate = DateTime.Now;

            await _productRepo.AddAsync(product);
            await _productRepo.SaveAsync();

            TempData["Success"] = $"'{product.Name}' ürünü başarıyla kataloğa eklendi.";
            return RedirectToAction(nameof(Products));
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                return RedirectToAction(nameof(Products));
            }

            // AUTOMAPPER: Product -> ProductFormViewModel
            var model = _mapper.Map<ProductFormViewModel>(product);

            ViewBag.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "Id", "CategoryName", product.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(ProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _categoryRepo.GetAllAsync(), "Id", "CategoryName", model.CategoryId);
                return View(model);
            }

            var product = await _productRepo.GetByIdAsync(model.Id);
            if (product == null)
            {
                return RedirectToAction(nameof(Products));
            }

            var uploadedPath = await SaveUploadedImageAsync(model.ImageFile);
            var existingImage = product.ImageUrl;

            // AUTOMAPPER: Formdaki değerleri mevcut Product nesnesinin üzerine aktar
            _mapper.Map(model, product);

            if (uploadedPath != null)
            {
                product.ImageUrl = uploadedPath;
            }
            else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
            {
                product.ImageUrl = model.ImageUrl.Trim();
            }
            else
            {
                product.ImageUrl = existingImage;
            }

            _productRepo.Update(product);
            await _productRepo.SaveAsync();

            TempData["Success"] = $"'{product.Name}' ürünü başarıyla güncellendi.";
            return RedirectToAction(nameof(Products));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product != null)
            {
                var hasOrders = await _orderItemRepo.AnyAsync(oi => oi.ProductId == id);
                if (hasOrders)
                {
                    product.IsActive = false;
                    _productRepo.Update(product);
                    await _productRepo.SaveAsync();
                    TempData["Info"] = $"'{product.Name}' geçmiş sipariş kayıtlarında yer aldığı için veri bütünlüğünü korumak adına arşivlenerek Pasif duruma alındı.";
                }
                else
                {
                    await _productRepo.DeleteAsync(id);
                    await _productRepo.SaveAsync();
                    TempData["Success"] = $"'{product.Name}' ürünü kalıcı olarak silindi.";
                }
            }

            return RedirectToAction(nameof(Products));
        }

        // AJAX İLE ÜRÜN AKTİF/PASİF DURUM DEĞİŞTİRME
        [HttpPost]
        public async Task<IActionResult> ToggleProductStatus(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            product.IsActive = !product.IsActive;
            _productRepo.Update(product);
            await _productRepo.SaveAsync();

            return Json(new
            {
                success = true,
                isActive = product.IsActive,
                statusText = product.IsActive ? "Aktif" : "Pasif"
            });
        }

        // AJAX İLE VİTRİN (ÖNE ÇIKAN) DURUM DEĞİŞTİRME
        [HttpPost]
        public async Task<IActionResult> ToggleProductFeatured(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            product.IsFeatured = !product.IsFeatured;
            _productRepo.Update(product);
            await _productRepo.SaveAsync();

            return Json(new
            {
                success = true,
                isFeatured = product.IsFeatured
            });
        }

        // AJAX İLE HIZLI STOK GÜNCELLEME
        [HttpPost]
        public async Task<IActionResult> UpdateProductStock(int id, int stock)
        {
            if (stock < 0)
            {
                return Json(new { success = false, message = "Stok 0'dan küçük olamaz." });
            }

            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            product.Stock = stock;
            _productRepo.Update(product);
            await _productRepo.SaveAsync();

            return Json(new
            {
                success = true,
                stock = product.Stock,
                isLow = product.Stock <= 5,
                message = $"'{product.Name}' stoğu {product.Stock} olarak güncellendi."
            });
        }

        // SİPARİŞ YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Orders(string? status = null)
        {
            ViewBag.SelectedStatus = status;

            var query = _orderRepo.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var orders = await query.OrderByDescending(o => o.OrderDate).ToListAsync();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _orderRepo.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // AJAX + SIGNALR İLE SİPARİŞ DURUMU GÜNCELLEME
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var allowedStatuses = new[] { "Beklemede", "Hazırlanıyor", "Kargoya Verildi", "Teslim Edildi", "İptal Edildi" };
            if (!allowedStatuses.Contains(status))
            {
                return Json(new { success = false, message = "Geçersiz sipariş durumu." });
            }

            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null)
            {
                return Json(new { success = false, message = "Sipariş bulunamadı." });
            }

            order.Status = status;
            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();

            // SignalR ile müşterinin açık olan Sipariş Takip ekranını da canlı güncelle
            await _hubContext.Clients.All.SendAsync("ReceiveOrderStatusChanged", new
            {
                orderId = order.Id,
                orderNumber = order.OrderNumber,
                newStatus = order.Status,
                updatedAt = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            });

            return Json(new
            {
                success = true,
                status = order.Status,
                message = $"Sipariş #{order.OrderNumber} durumu '{order.Status}' olarak güncellendi."
            });
        }

        // MÜŞTERİ YORUMLARI YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            var reviews = await _reviewRepo.Query()
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleReviewApproval(int id)
        {
            var review = await _reviewRepo.GetByIdAsync(id);
            if (review == null)
            {
                return Json(new { success = false, message = "Yorum bulunamadı." });
            }

            review.IsApproved = !review.IsApproved;
            _reviewRepo.Update(review);
            await _reviewRepo.SaveAsync();

            return Json(new
            {
                success = true,
                isApproved = review.IsApproved,
                statusText = review.IsApproved ? "Yayında" : "Gizli"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _reviewRepo.DeleteAsync(id);
            await _reviewRepo.SaveAsync();
            TempData["Success"] = "Değerlendirme silindi.";
            return RedirectToAction(nameof(Reviews));
        }

        // İNDİRİM KUPONU YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> Coupons()
        {
            var coupons = await _couponRepo.Query()
                .OrderByDescending(c => c.IsActive)
                .ThenByDescending(c => c.Id)
                .ToListAsync();

            ViewBag.NewCoupon = new CouponFormViewModel
            {
                DiscountPercent = 15,
                ExpiryDate = DateTime.Now.AddMonths(3),
                IsActive = true
            };

            return View(coupons);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCoupon(CouponFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Lütfen kupon bilgilerini eksiksiz doldurunuz.";
                return RedirectToAction(nameof(Coupons));
            }

            var code = model.Code.Trim().ToUpperInvariant();
            if (await _couponRepo.AnyAsync(c => c.Code.ToUpper() == code))
            {
                TempData["Error"] = $"'{code}' kodlu kupon zaten mevcut.";
                return RedirectToAction(nameof(Coupons));
            }

            // AUTOMAPPER: CouponFormViewModel -> Coupon
            var coupon = _mapper.Map<Coupon>(model);
            coupon.Code = code;
            await _couponRepo.AddAsync(coupon);
            await _couponRepo.SaveAsync();

            TempData["Success"] = $"'{code}' indirim kuponu başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Coupons));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleCouponStatus(int id)
        {
            var coupon = await _couponRepo.GetByIdAsync(id);
            if (coupon == null)
            {
                return Json(new { success = false, message = "Kupon bulunamadı." });
            }

            coupon.IsActive = !coupon.IsActive;
            _couponRepo.Update(coupon);
            await _couponRepo.SaveAsync();

            return Json(new
            {
                success = true,
                isActive = coupon.IsActive,
                statusText = coupon.IsActive ? "Aktif" : "Pasif"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            await _couponRepo.DeleteAsync(id);
            await _couponRepo.SaveAsync();
            TempData["Success"] = "Kupon silindi.";
            return RedirectToAction(nameof(Coupons));
        }
    }
}
