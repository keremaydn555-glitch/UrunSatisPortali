using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrunSatisPortali.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required, StringLength(30)]
        [Display(Name = "Sipariş No")]
        public string OrderNumber { get; set; } = string.Empty;

        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        [Required(ErrorMessage = "Müşteri adı zorunludur."), StringLength(120)]
        [Display(Name = "Alıcı Ad Soyad")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur."), EmailAddress, StringLength(150)]
        [Display(Name = "E-posta")]
        public string CustomerEmail { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Telefon")]
        public string? CustomerPhone { get; set; }

        [StringLength(60)]
        [Display(Name = "Şehir")]
        public string? ShippingCity { get; set; }

        [Required(ErrorMessage = "Teslimat adresi zorunludur."), StringLength(350)]
        [Display(Name = "Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Sipariş Notu")]
        public string? OrderNote { get; set; }

        [StringLength(50)]
        [Display(Name = "Ödeme Yöntemi")]
        public string PaymentMethod { get; set; } = "Kredi / Banka Kartı";

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [StringLength(40)]
        public string? CouponCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Toplam Tutar")]
        public decimal TotalAmount { get; set; }

        [StringLength(50)]
        [Display(Name = "Sipariş Durumu")]
        public string Status { get; set; } = "Beklemede";

        [Display(Name = "Sipariş Tarihi")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}
