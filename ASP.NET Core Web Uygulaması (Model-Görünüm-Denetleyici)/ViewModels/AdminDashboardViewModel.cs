using UrunSatisPortali.Models;

namespace UrunSatisPortali.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int CategoryCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
        public List<Product> Products { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
        public decimal MonthlySales { get; set; }
    }
}