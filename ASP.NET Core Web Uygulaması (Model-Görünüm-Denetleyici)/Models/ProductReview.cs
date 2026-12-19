using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models
{
    public class ProductReview
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Değerlendiren")]
        public string UserFullName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [Display(Name = "Puan")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Yorum metni zorunludur.")]
        [StringLength(600, ErrorMessage = "Yorum en fazla 600 karakter olabilir.")]
        [Display(Name = "Yorum")]
        public string Comment { get; set; } = string.Empty;

        [Display(Name = "Onaylı")]
        public bool IsApproved { get; set; } = true;

        [Display(Name = "Tarih")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
