using System.ComponentModel.DataAnnotations;

namespace UrunSatisPortali.ViewModels
{
    public class RoleItemViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int UserCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsSystemRole => Name == "Admin" || Name == "Customer" || Name == "Manager";
    }

    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Rol adı zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Rol adı 2-50 karakter arasında olmalıdır.")]
        [Display(Name = "Rol Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Rol Açıklaması")]
        public string? Description { get; set; }
    }

    public class RoleManagementPageViewModel
    {
        public List<RoleItemViewModel> Roles { get; set; } = new();
        public CreateRoleViewModel NewRole { get; set; } = new();
    }

    public class UserWithRolesViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public int OrderCount { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class RoleAssignItemViewModel
    {
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsAssigned { get; set; }
    }

    public class UserRoleAssignViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<RoleAssignItemViewModel> RoleAssignments { get; set; } = new();
    }
}
