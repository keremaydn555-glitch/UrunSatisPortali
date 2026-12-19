using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [StringLength(60)]
        [Display(Name = "İkon Sınıfı")]
        public string IconClass { get; set; } = "bi-grid";

        [Display(Name = "Sıralama")]
        public int DisplayOrder { get; set; } = 1;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
