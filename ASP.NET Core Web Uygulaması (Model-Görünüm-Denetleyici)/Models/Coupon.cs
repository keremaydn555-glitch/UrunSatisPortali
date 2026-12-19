using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrunSatisPortali.Models
{
    public class Coupon
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kupon kodu zorunludur.")]
        [StringLength(40)]
        [Display(Name = "Kupon Kodu")]
        public string Code { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Range(1, 90, ErrorMessage = "İndirim oranı %1 ile %90 arasında olmalıdır.")]
        [Display(Name = "İndirim Oranı (%)")]
        public int DiscountPercent { get; set; } = 10;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Minimum Sepet Tutarı (₺)")]
        public decimal MinOrderAmount { get; set; } = 0;

        [Display(Name = "Son Kullanma Tarihi")]
        public DateTime ExpiryDate { get; set; } = DateTime.Now.AddMonths(3);

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
