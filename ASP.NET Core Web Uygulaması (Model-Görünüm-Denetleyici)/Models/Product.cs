using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrunSatisPortali.Models
{
    public class Product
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

        [StringLength(250)]
        [Display(Name = "Kısa Açıklama")]
        public string? ShortDescription { get; set; }

        [Display(Name = "Detaylı Açıklama")]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, 9999999, ErrorMessage = "Geçerli bir fiyat giriniz.")]
        [Display(Name = "Satış Fiyatı (₺)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Eski Fiyat (₺)")]
        public decimal? OldPrice { get; set; }

        [Range(0, 100000, ErrorMessage = "Stok adedi 0'dan küçük olamaz.")]
        [Display(Name = "Stok Adedi")]
        public int Stock { get; set; }

        [StringLength(500)]
        [Display(Name = "Görsel URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Öne Çıkan Ürün")]
        public bool IsFeatured { get; set; } = false;

        [Display(Name = "Satışta (Aktif)")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Görüntülenme")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "Eklenme Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        [NotMapped]
        public int DiscountPercentage =>
            OldPrice.HasValue && OldPrice.Value > Price
                ? (int)Math.Round((OldPrice.Value - Price) / OldPrice.Value * 100)
                : 0;

        [NotMapped]
        public double AverageRating =>
            Reviews != null && Reviews.Any(r => r.IsApproved)
                ? Math.Round(Reviews.Where(r => r.IsApproved).Average(r => r.Rating), 1)
                : 0;

        [NotMapped]
        public int ApprovedReviewCount =>
            Reviews?.Count(r => r.IsApproved) ?? 0;
    }
}
