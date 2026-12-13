using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search)
        {
            ViewBag.Categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchTerm = search;

            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive && p.Category != null && p.Category.IsActive);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
            }

            var products = await query.OrderByDescending(p => p.Id).ToListAsync();
            return View(products);
        }
    }
}