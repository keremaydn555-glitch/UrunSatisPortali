using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Controllers
{
    public class CartController : Controller
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Order> _orderRepo;

        public CartController(IRepository<Product> productRepo, IRepository<Order> orderRepo)
        {
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        private List<CartItem> GetCart()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(sessionData))
                return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(sessionData) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        public IActionResult AddToCart(int productId)
        {
            var product = _productRepo.GetById(productId);
            if (product != null)
            {
                var cart = GetCart();
                var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Price = product.Price,
                        Quantity = 1
                    });
                }
                SaveCart(cart);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (cart.Any())
            {
                var order = new Order
                {
                    OrderDate = DateTime.Now,
                    TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                    CustomerName = User.Identity?.Name ?? "Misafir Müşteri",
                    CustomerEmail = "musteri@portal.com",
                    ShippingAddress = "Portal Siparişi",
                    Status = "Tamamlandı",
                    OrderItems = cart.Select(x => new OrderItem
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity,
                        UnitPrice = x.Price
                    }).ToList()
                };

                // Satılan ürünlerin stok adedini düşür
                foreach (var item in cart)
                {
                    var product = _productRepo.GetById(item.ProductId);
                    if (product != null && product.Stock >= item.Quantity)
                    {
                        product.Stock -= item.Quantity;
                        _productRepo.Update(product);
                    }
                }

                _orderRepo.Add(order);
                _orderRepo.Save();

                HttpContext.Session.Remove("Cart");
                TempData["Success"] = "Siparişiniz başarıyla oluşturuldu!";
            }
            return RedirectToAction("Index", "Home");
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}