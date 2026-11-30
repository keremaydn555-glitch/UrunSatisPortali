using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Category> _categoryRepo;
        private readonly IRepository<Order> _orderRepo;

        public AdminController(
            IRepository<Product> productRepo,
            IRepository<Category> categoryRepo,
            IRepository<Order> orderRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
            _orderRepo = orderRepo;
        }

        // Yönetim Paneli Ana Sayfa (Dashboard)
        public IActionResult Index()
        {
            var model = new AdminDashboardViewModel
            {
                CategoryCount = _categoryRepo.GetAll().Count,
                ProductCount = _productRepo.GetAll().Count,
                OrderCount = _orderRepo.GetAll().Count,
                Products = _productRepo.GetAll(p => p.Category!)
            };

            return View(model);
        }

        // Yeni Ürün Ekleme Sayfası (GET)
        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "CategoryName");
            return View();
        }

        // Yeni Ürün Kaydetme İşlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepo.Add(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        // Ürün Düzenleme Sayfası (GET)
        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        // Ürün Güncelleme İşlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                _productRepo.Update(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(_categoryRepo.GetAll(), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        // Ürün Silme İşlemi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(int id)
        {
            var product = _productRepo.GetById(id);
            if (product != null)
            {
                _productRepo.Delete(id);
                _productRepo.Save();
            }

            return RedirectToAction(nameof(Index));
        }

        // AJAX ile Sayfa Yenilemeden Aktif/Pasif Durum Değiştirme
        [HttpPost]
        public IActionResult ToggleProductStatus(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null)
            {
                return Json(new { success = false, message = "Ürün bulunamadı." });
            }

            product.IsActive = !product.IsActive;
            _productRepo.Update(product);
            _productRepo.Save();

            return Json(new
            {
                success = true,
                isActive = product.IsActive,
                statusText = product.IsActive ? "Aktif" : "Pasif"
            });
        }
    }
}