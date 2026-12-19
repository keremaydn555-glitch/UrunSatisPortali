using System.ComponentModel.DataAnnotations;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Coupon> ActiveCoupons { get; set; } = new();
        public HashSet<int> FavoriteProductIds { get; set; } = new();

        public int? SelectedCategoryId { get; set; }
        public string? SearchTerm { get; set; }
        public string SortBy { get; set; } = "newest";
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool OnlyInStock { get; set; }
        public int TotalProductCount { get; set; }
    }

    public class ProductDetailViewModel
    {
        public Product Product { get; set; } = new();
        public List<Product> RelatedProducts { get; set; } = new();
        public List<ProductReview> Reviews { get; set; } = new();
        public bool IsFavorite { get; set; }
        public bool HasPurchased { get; set; }
        public ReviewInputViewModel NewReview { get; set; } = new();
    }

    public class ReviewInputViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 5, ErrorMessage = "Lütfen 1 ile 5 arasında bir puan seçiniz.")]
        [Display(Name = "Puanınız")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Lütfen yorumunuzu yazınız.")]
        [StringLength(600, MinimumLength = 5, ErrorMessage = "Yorumunuz 5 ile 600 karakter arasında olmalıdır.")]
        [Display(Name = "Değerlendirmeniz")]
        public string Comment { get; set; } = string.Empty;
    }

    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Brand { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int MaxStock { get; set; }
        public decimal LineTotal => Price * Quantity;
    }

    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new();
        public decimal SubTotal => Items.Sum(i => i.LineTotal);
        public string? AppliedCouponCode { get; set; }
        public int DiscountPercent { get; set; }
        public decimal DiscountAmount => Math.Round(SubTotal * DiscountPercent / 100m, 2);
        public decimal FreeShippingThreshold { get; set; } = 1000m;
        public decimal ShippingFee => (!Items.Any() || (SubTotal - DiscountAmount) >= FreeShippingThreshold) ? 0m : 49.90m;
        public decimal GrandTotal => Math.Max(0, SubTotal - DiscountAmount + ShippingFee);
        public int TotalItemCount => Items.Sum(i => i.Quantity);
    }

    public class CheckoutViewModel
    {
        public CartViewModel Cart { get; set; } = new();

        [Required(ErrorMessage = "Alıcı Ad Soyad alanı zorunludur.")]
        [StringLength(120)]
        [Display(Name = "Alıcı Ad Soyad")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta Adresi")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(30)]
        [Display(Name = "Cep Telefonu")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şehir seçimi zorunludur.")]
        [StringLength(60)]
        [Display(Name = "Şehir")]
        public string ShippingCity { get; set; } = string.Empty;

        [Required(ErrorMessage = "Açık teslimat adresi zorunludur.")]
        [StringLength(350, MinimumLength = 10, ErrorMessage = "Lütfen en az 10 karakterli açık adres giriniz.")]
        [Display(Name = "Açık Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Sipariş Notu (İsteğe Bağlı)")]
        public string? OrderNote { get; set; }

        [Required(ErrorMessage = "Ödeme yöntemi seçiniz.")]
        [Display(Name = "Ödeme Yöntemi")]
        public string PaymentMethod { get; set; } = "Kredi / Banka Kartı";
    }
}
