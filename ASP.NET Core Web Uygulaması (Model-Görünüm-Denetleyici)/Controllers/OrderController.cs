using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;
using UrunSatisPortali.Repositories;

namespace UrunSatisPortali.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderRepository _orderRepo;
        private readonly UserManager<AppUser> _userManager;

        public OrderController(IOrderRepository orderRepo, UserManager<AppUser> userManager)
        {
            _orderRepo = orderRepo;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var order = await _orderRepo.Query()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var lastOrderId = HttpContext.Session.GetInt32("LastOrderId");
            var currentUserId = _userManager.GetUserId(User);
            bool isAllowed = (lastOrderId == id)
                             || (!string.IsNullOrEmpty(currentUserId) && order.AppUserId == currentUserId)
                             || User.IsInRole("Admin")
                             || User.IsInRole("Manager");

            if (!isAllowed)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(order);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = await _orderRepo.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.AppUserId == user.Id || o.CustomerEmail == user.Email)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderRepo.Query()
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var lastOrderId = HttpContext.Session.GetInt32("LastOrderId");
            var user = User.Identity?.IsAuthenticated == true ? await _userManager.GetUserAsync(User) : null;

            bool isAllowed = (lastOrderId == id)
                             || (user != null && (order.AppUserId == user.Id || order.CustomerEmail == user.Email))
                             || User.IsInRole("Admin")
                             || User.IsInRole("Manager");

            if (!isAllowed)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            return View(order);
        }
    }
}
