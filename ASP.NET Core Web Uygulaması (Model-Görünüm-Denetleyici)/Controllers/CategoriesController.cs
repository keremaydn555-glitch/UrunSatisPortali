using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryRepository categoryRepo, IProductRepository productRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepo.Query()
                .Include(c => c.Products)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.CategoryName)
                .ToListAsync();

            return View(categories);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryRepo.Query()
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id.Value);

            if (category == null) return NotFound();

            return View(category);
        }

        public IActionResult Create()
        {
            return View(new CategoryFormViewModel { IsActive = true, DisplayOrder = 1, IconClass = "bi-grid" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // AUTOMAPPER: CategoryFormViewModel -> Category
            var category = _mapper.Map<Category>(model);
            if (string.IsNullOrWhiteSpace(category.IconClass)) category.IconClass = "bi-grid";

            await _categoryRepo.AddAsync(category);
            await _categoryRepo.SaveAsync();

            TempData["Success"] = $"'{category.CategoryName}' kategorisi başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryRepo.GetByIdAsync(id.Value);
            if (category == null) return NotFound();

            // AUTOMAPPER: Category -> CategoryFormViewModel
            var model = _mapper.Map<CategoryFormViewModel>(category);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) return NotFound();

            // AUTOMAPPER: Formdaki değerleri mevcut Category nesnesine aktar
            _mapper.Map(model, category);
            if (string.IsNullOrWhiteSpace(category.IconClass)) category.IconClass = "bi-grid";

            _categoryRepo.Update(category);
            await _categoryRepo.SaveAsync();

            TempData["Success"] = $"'{category.CategoryName}' kategorisi güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _categoryRepo.Query()
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id.Value);

            if (category == null) return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hasProducts = await _productRepo.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                TempData["Error"] = "Bu kategoriye bağlı ürünler bulunduğu için silinemez. Bunun yerine kategoriyi Pasif duruma alabilirsiniz.";
                return RedirectToAction(nameof(Index));
            }

            await _categoryRepo.DeleteAsync(id);
            await _categoryRepo.SaveAsync();

            TempData["Success"] = "Kategori başarıyla silindi.";
            return RedirectToAction(nameof(Index));
        }

        // AJAX İLE KATEGORİ AKTİF/PASİF DURUM GÜNCELLEME
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return Json(new { success = false, message = "Kategori bulunamadı." });
            }

            category.IsActive = !category.IsActive;
            _categoryRepo.Update(category);
            await _categoryRepo.SaveAsync();

            return Json(new
            {
                success = true,
                isActive = category.IsActive,
                statusText = category.IsActive ? "Aktif" : "Pasif"
            });
        }
    }
}
