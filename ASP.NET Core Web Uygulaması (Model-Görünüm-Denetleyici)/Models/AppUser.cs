using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace UrunSatisPortali.Models
{
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string FullName { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Şehir")]
        public string? City { get; set; }

        [StringLength(350)]
        [Display(Name = "Teslimat Adresi")]
        public string? Address { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Aktif Üye")]
        public bool IsActive { get; set; } = true;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }

    public class AppRole : IdentityRole
    {
        [StringLength(200)]
        [Display(Name = "Rol Açıklaması")]
        public string? Description { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
