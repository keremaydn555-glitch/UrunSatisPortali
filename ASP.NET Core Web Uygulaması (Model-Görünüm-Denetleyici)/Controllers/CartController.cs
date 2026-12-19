using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using UrunSatisPortali.Hubs;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    public class CartController : Controller
    {
        private const string CartSessionKey = "Cart";
        private const string CouponSessionKey = "AppliedCoupon";

        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly ICouponRepository _couponRepo;
        private readonly IFavoriteRepository _favoriteRepo;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHubContext<OrderHub> _hubContext;
        private readonly IMapper _mapper;

        public CartController(
            IProductRepository productRepo,
            IOrderRepository orderRepo,
            ICouponRepository couponRepo,
            IFavoriteRepository favoriteRepo,
            UserManager<AppUser> userManager,
            IHubContext<OrderHub> hubContext,
            IMapper mapper)
        {
            _mapper = mapper;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
            _couponRepo = couponRepo;
            _favoriteRepo = favoriteRepo;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        private List<CartItemViewModel> GetCartItems()
        {
            var sessionData = HttpContext.Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(sessionData))
                return new List<CartItemViewModel>();

            return JsonSerializer.Deserialize<List<CartItemViewModel>>(sessionData) ?? new List<CartItemViewModel>();
        }

        private void SaveCartItems(List<CartItemViewModel> items)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(items));
        }

        private async Task<CartViewModel> BuildCartViewModelAsync()
        {
            var items = GetCartItems();
            var model = new CartViewModel { Items = items };

            var couponCode = HttpContext.Session.GetString(CouponSessionKey);
            if (!string.IsNullOrWhiteSpace(couponCode) && items.Any())
            {
                var coupon = await _couponRepo.FirstOrDefaultAsync(c =>
                    c.Code == couponCode && c.IsActive && c.ExpiryDate >= DateTime.Now);

                if (coupon != null && model.SubTotal >= coupon.MinOrderAmount)
                {
                    model.AppliedCouponCode = coupon.Code;
                    model.DiscountPercent = coupon.DiscountPercent;
                }
                else
                {
                    HttpContext.Session.Remove(CouponSessionKey);
                }
            }

            return model;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await BuildCartViewModelAsync();
            return View(model);
        }

        // AJAX ÜST MENÜ SEPET VE FAVORİ SAYACI
        [HttpGet]
        public async Task<IActionResult> Summary()
        {
            var items = GetCartItems();
            int favCount = 0;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (!string.IsNullOrEmpty(userId))
                {
                    favCount = await _favoriteRepo.CountAsync(f => f.AppUserId == userId);
                }
            }

            return Json(new
            {
                cartCount = items.Sum(i => i.Quantity),
                favCount
            });
        }

        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product != null && product.IsActive && product.Stock > 0)
            {
                var cart = GetCartItems();
                var existing = cart.FirstOrDefault(c => c.ProductId == productId);
                var qtyToAdd = Math.Max(1, quantity);

                if (existing != null)
                {
                    existing.Quantity = Math.Min(product.Stock, existing.Quantity + qtyToAdd);
                    existing.Price = product.Price;
                    existing.MaxStock = product.Stock;
                }
                else
                {
                    // AUTOMAPPER: Product -> CartItemViewModel
                    var newItem = _mapper.Map<CartItemViewModel>(product);
                    newItem.Quantity = Math.Min(product.Stock, qtyToAdd);
                    cart.Add(newItem);
                }

                SaveCartItems(cart);
                TempData["Success"] = $"'{product.Name}' sepetinize eklendi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // AJAX İLE SAYFA YENİLENMEDEN SEPETE ÜRÜN EKLEME
        [HttpPost]
        public async Task<IActionResult> AddToCartAjax(int productId, int quantity = 1)
        {
            var product = await _productRepo.GetByIdAsync(productId);
            if (product == null || !product.IsActive)
            {
                return Json(new { success = false, message = "Ürün bulunamadı veya satışta değil." });
            }

            if (product.Stock <= 0)
            {
                return Json(new { success = false, message = "Bu ürünün stoğu tükenmiştir." });
            }

            var cart = GetCartItems();
            var existing = cart.FirstOrDefault(c => c.ProductId == productId);
            var qtyToAdd = Math.Max(1, quantity);

            if (existing != null)
            {
                if (existing.Quantity + qtyToAdd > product.Stock)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Stok sınırına ulaşıldı (Maksimum {product.Stock} adet eklenebilir)."
                    });
                }
                existing.Quantity += qtyToAdd;
                existing.Price = product.Price;
                existing.MaxStock = product.Stock;
            }
            else
            {
                // AUTOMAPPER: Product -> CartItemViewModel
                var newItem = _mapper.Map<CartItemViewModel>(product);
                newItem.Quantity = Math.Min(product.Stock, qtyToAdd);
                cart.Add(newItem);
            }

            SaveCartItems(cart);
            var vm = await BuildCartViewModelAsync();

            return Json(new
            {
                success = true,
                cartCount = vm.TotalItemCount,
                grandTotal = vm.GrandTotal.ToString("C2"),
                message = $"'{product.Name}' sepetinize eklendi!"
            });
        }

        // AJAX İLE SEPETTEKİ ÜRÜN ADEDİNİ ARTIR / AZALT
        [HttpPost]
        public async Task<IActionResult> UpdateQuantityAjax(int productId, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item == null)
            {
                return Json(new { success = false, message = "Ürün sepette bulunamadı." });
            }

            bool removed = false;
            if (quantity <= 0)
            {
                cart.Remove(item);
                removed = true;
            }
            else
            {
                var product = await _productRepo.GetByIdAsync(productId);
                var maxStock = product?.Stock ?? item.MaxStock;
                if (quantity > maxStock)
                {
                    return Json(new { success = false, message = $"Stokta en fazla {maxStock} adet bulunmaktadır." });
                }
                item.Quantity = quantity;
                item.MaxStock = maxStock;
            }

            SaveCartItems(cart);
            var vm = await BuildCartViewModelAsync();

            return Json(new
            {
                success = true,
                removed,
                quantity = removed ? 0 : item.Quantity,
                lineTotal = removed ? "₺0,00" : item.LineTotal.ToString("C2"),
                subTotal = vm.SubTotal.ToString("C2"),
                discountAmount = vm.DiscountAmount.ToString("C2"),
                shippingFee = vm.ShippingFee == 0 ? "Ücretsiz" : vm.ShippingFee.ToString("C2"),
                grandTotal = vm.GrandTotal.ToString("C2"),
                cartCount = vm.TotalItemCount,
                appliedCoupon = vm.AppliedCouponCode
            });
        }

        // AJAX İLE İNDİRİM KUPONU UYGULAMA
        [HttpPost]
        public async Task<IActionResult> ApplyCouponAjax(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Json(new { success = false, message = "Lütfen bir kupon kodu giriniz." });
            }

            var normalized = code.Trim().ToUpperInvariant();
            var coupon = await _couponRepo.FirstOrDefaultAsync(c =>
                c.Code.ToUpper() == normalized && c.IsActive);

            if (coupon == null)
            {
                return Json(new { success = false, message = "Geçersiz veya pasif kupon kodu." });
            }

            if (coupon.ExpiryDate < DateTime.Now)
            {
                return Json(new { success = false, message = "Bu kuponun kullanım süresi dolmuştur." });
            }

            var items = GetCartItems();
            var subTotal = items.Sum(i => i.LineTotal);
            if (subTotal < coupon.MinOrderAmount)
            {
                return Json(new
                {
                    success = false,
                    message = $"Bu kupon en az {coupon.MinOrderAmount:C2} tutarındaki sepetlerde geçerlidir."
                });
            }

            HttpContext.Session.SetString(CouponSessionKey, coupon.Code);
            var vm = await BuildCartViewModelAsync();

            return Json(new
            {
                success = true,
                code = coupon.Code,
                discountPercent = coupon.DiscountPercent,
                subTotal = vm.SubTotal.ToString("C2"),
                discountAmount = vm.DiscountAmount.ToString("C2"),
                shippingFee = vm.ShippingFee == 0 ? "Ücretsiz" : vm.ShippingFee.ToString("C2"),
                grandTotal = vm.GrandTotal.ToString("C2"),
                message = $"%{coupon.DiscountPercent} indirim kuponu uygulandı!"
            });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveCouponAjax()
        {
            HttpContext.Session.Remove(CouponSessionKey);
            var vm = await BuildCartViewModelAsync();

            return Json(new
            {
                success = true,
                subTotal = vm.SubTotal.ToString("C2"),
                discountAmount = vm.DiscountAmount.ToString("C2"),
                shippingFee = vm.ShippingFee == 0 ? "Ücretsiz" : vm.ShippingFee.ToString("C2"),
                grandTotal = vm.GrandTotal.ToString("C2")
            });
        }

        public IActionResult Remove(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.Remove(CouponSessionKey);
            return RedirectToAction(nameof(Index));
        }

        // SİPARİŞ TAMAMLAMA SAYFASI (GET)
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cartVm = await BuildCartViewModelAsync();
            if (!cartVm.Items.Any())
            {
                TempData["Info"] = "Sipariş oluşturmak için sepetinize ürün ekleyiniz.";
                return RedirectToAction("Index", "Home");
            }

            var model = new CheckoutViewModel { Cart = cartVm };

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    model.CustomerName = user.FullName;
                    model.CustomerEmail = user.Email ?? string.Empty;
                    model.CustomerPhone = user.PhoneNumber ?? string.Empty;
                    model.ShippingCity = user.City ?? "İstanbul";
                    model.ShippingAddress = user.Address ?? string.Empty;
                }
            }

            return View(model);
        }

        // SİPARİŞ OLUŞTURMA + STOK DÜŞME + SIGNALR CANLI ADMİN BİLDİRİMİ (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var cartVm = await BuildCartViewModelAsync();
            model.Cart = cartVm;

            if (!cartVm.Items.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Stok kontrolü
            foreach (var item in cartVm.Items)
            {
                var dbProduct = await _productRepo.GetByIdAsync(item.ProductId);
                if (dbProduct == null || !dbProduct.IsActive || dbProduct.Stock < item.Quantity)
                {
                    ModelState.AddModelError(string.Empty, $"'{item.ProductName}' ürünü için yeterli stok kalmadı (Mevcut: {dbProduct?.Stock ?? 0}).");
                    return View(model);
                }
            }

            var userId = User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;
            var orderNumber = $"USP-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

            // AUTOMAPPER: CheckoutViewModel -> Order ve CartItemViewModel -> OrderItem
            var order = _mapper.Map<Order>(model);
            order.OrderNumber = orderNumber;
            order.AppUserId = userId;
            order.SubTotal = cartVm.SubTotal;
            order.ShippingFee = cartVm.ShippingFee;
            order.DiscountAmount = cartVm.DiscountAmount;
            order.CouponCode = cartVm.AppliedCouponCode;
            order.TotalAmount = cartVm.GrandTotal;
            order.OrderItems = _mapper.Map<List<OrderItem>>(cartVm.Items);

            var lowStockAlerts = new List<string>();
            foreach (var item in cartVm.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock = Math.Max(0, product.Stock - item.Quantity);
                    _productRepo.Update(product);

                    if (product.Stock <= 3)
                    {
                        lowStockAlerts.Add($"{product.Name} (Kalan Stok: {product.Stock})");
                    }
                }
            }

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveAsync();

            HttpContext.Session.Remove(CartSessionKey);
            HttpContext.Session.Remove(CouponSessionKey);
            HttpContext.Session.SetInt32("LastOrderId", order.Id);

            // SIGNALR İLE YÖNETİCİ PANELİNE GERÇEK ZAMANLI YENİ SİPARİŞ BİLDİRİMİ GÖNDER
            var itemSummary = string.Join(", ", order.OrderItems.Select(i => $"{i.ProductName} ({i.Quantity}x)"));
            await _hubContext.Clients.Group("Admins").SendAsync("ReceiveNewOrder", new
            {
                orderId = order.Id,
                orderNumber = order.OrderNumber,
                customerName = order.CustomerName,
                city = order.ShippingCity,
                paymentMethod = order.PaymentMethod,
                itemsSummary = itemSummary,
                totalAmount = order.TotalAmount,
                totalFormatted = order.TotalAmount.ToString("C2"),
                orderDate = order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
                status = order.Status
            });

            if (lowStockAlerts.Any())
            {
                await _hubContext.Clients.Group("Admins").SendAsync("ReceiveAdminActivity", new
                {
                    type = "stock",
                    title = "Kritik Stok Uyarısı!",
                    message = string.Join(" | ", lowStockAlerts),
                    time = DateTime.Now.ToString("HH:mm:ss")
                });
            }

            return RedirectToAction("Success", "Order", new { id = order.Id });
        }
    }
}
