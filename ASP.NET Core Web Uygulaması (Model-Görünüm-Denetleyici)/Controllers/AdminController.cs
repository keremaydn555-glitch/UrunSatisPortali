using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        public IActionResult Index()
        {
            var model = new AdminDashboardViewModel
            {
                CategoryCount = _categoryRepo.GetAll().Count,
                ProductCount = _productRepo.GetAll().Count,
                OrderCount = _orderRepo.GetAll().Count,
                Products = _productRepo
                    .GetAll(p => p.Category!)
                    .OrderByDescending(p => p.Id)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = _categoryRepo.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                product.CreatedDate = DateTime.Now;
                _productRepo.Add(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = _categoryRepo.GetAll();
            return View(product);
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _productRepo.GetById(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _categoryRepo.GetAll();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProduct(int id, Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _productRepo.Update(product);
                _productRepo.Save();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = _categoryRepo.GetAll();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteProduct(int id)
        {
            _productRepo.Delete(id);
            _productRepo.Save();
            return RedirectToAction(nameof(Index));
        }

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