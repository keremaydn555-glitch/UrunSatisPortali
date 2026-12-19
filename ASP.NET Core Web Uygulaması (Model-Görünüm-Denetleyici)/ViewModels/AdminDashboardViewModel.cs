using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int CategoryCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
        public int UserCount { get; set; }
        public int PendingOrderCount { get; set; }
        public int LowStockCount { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal MonthlySales { get; set; }
        public decimal TodaySales { get; set; }

        public List<Product> Products { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
        public List<ProductReview> RecentReviews { get; set; } = new();
        public List<CategorySalesStatViewModel> CategorySalesStats { get; set; } = new();
    }

    public class CategorySalesStatViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int ProductCount { get; set; }
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
    }

    public class ProductFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(80)]
        [Display(Name = "Marka")]
        public string? Brand { get; set; }

        [StringLength(50)]
        [Display(Name = "Stok Kodu (SKU)")]
        public string? SKU { get; set; }

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Satış fiyatı zorunludur.")]
        [Range(0.01, 9999999, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        [Display(Name = "Satış Fiyatı (₺)")]
        public decimal Price { get; set; }

        [Range(0.01, 9999999, ErrorMessage = "Geçerli bir eski fiyat giriniz.")]
        [Display(Name = "İndirim Öncesi Eski Fiyat (₺ - İsteğe Bağlı)")]
        public decimal? OldPrice { get; set; }

        [Required(ErrorMessage = "Stok adedi zorunludur.")]
        [Range(0, 100000, ErrorMessage = "Stok 0'dan küçük olamaz.")]
        [Display(Name = "Stok Adedi")]
        public int Stock { get; set; }

        [StringLength(250)]
        [Display(Name = "Kısa Özet Açıklama")]
        public string? ShortDescription { get; set; }

        [Display(Name = "Detaylı Ürün Açıklaması")]
        public string? Description { get; set; }

        [StringLength(500)]
        [Display(Name = "Görsel URL (veya Bilgisayardan Yükleyin)")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Ürün Görseli Yükle")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Ana Sayfada Öne Çıkar")]
        public bool IsFeatured { get; set; } = false;

        [Display(Name = "Satışta (Aktif)")]
        public bool IsActive { get; set; } = true;
    }

    public class CategoryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Kategori Adı")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [StringLength(60)]
        [Display(Name = "İkon (Bootstrap Icons)")]
        public string IconClass { get; set; } = "bi-grid";

        [Range(1, 100)]
        [Display(Name = "Gösterim Sırası")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Aktif Kategori")]
        public bool IsActive { get; set; } = true;
    }

    public class CouponFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kupon kodu zorunludur.")]
        [StringLength(40)]
        [Display(Name = "Kupon Kodu")]
        public string Code { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Kampanya Açıklaması")]
        public string? Description { get; set; }

        [Range(1, 90, ErrorMessage = "İndirim oranı %1 ile %90 arasında olmalıdır.")]
        [Display(Name = "İndirim Oranı (%)")]
        public int DiscountPercent { get; set; } = 10;

        [Range(0, 999999)]
        [Display(Name = "Minimum Sepet Tutarı (₺)")]
        public decimal MinOrderAmount { get; set; } = 0;

        [Display(Name = "Son Kullanma Tarihi")]
        public DateTime ExpiryDate { get; set; } = DateTime.Now.AddMonths(3);

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
