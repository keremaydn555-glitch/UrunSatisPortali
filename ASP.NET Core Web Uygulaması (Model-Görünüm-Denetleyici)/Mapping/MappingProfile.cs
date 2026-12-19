using AutoMapper;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Mapping
{
    /// <summary>
    /// AUTOMAPPER OTOMATİK MAPPING PROFİLİ
    /// Entity (Model) <-> ViewModel dönüşümlerinin tamamı bu sınıfta merkezi olarak tanımlanır.
    /// Controller'lar IMapper arayüzü ile _mapper.Map&lt;Hedef&gt;(kaynak) şeklinde kullanır.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===================== ÜRÜN =====================
            // Product -> ProductFormViewModel (Ürün düzenleme formunu doldurma)
            CreateMap<Product, ProductFormViewModel>()
                .ForMember(dest => dest.ImageFile, opt => opt.Ignore());

            // ProductFormViewModel -> Product (Ürün ekleme / güncelleme)
            CreateMap<ProductFormViewModel, Product>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore())      // Görsel yükleme Controller'da işlenir
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ViewCount, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.Reviews, opt => opt.Ignore())
                .ForMember(dest => dest.Favorites, opt => opt.Ignore());

            // Product -> CartItemViewModel (Sepete ekleme)
            CreateMap<Product, CartItemViewModel>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.MaxStock, opt => opt.MapFrom(src => src.Stock))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl ?? "/images/products/macbook-pro.jpg"))
                .ForMember(dest => dest.Quantity, opt => opt.Ignore());

            // ===================== KATEGORİ =====================
            CreateMap<Category, CategoryFormViewModel>().ReverseMap()
                .ForMember(dest => dest.Products, opt => opt.Ignore());

            // ===================== KUPON =====================
            CreateMap<Coupon, CouponFormViewModel>().ReverseMap();

            // ===================== SİPARİŞ =====================
            // CheckoutViewModel -> Order (Teslimat formundan sipariş oluşturma)
            CreateMap<CheckoutViewModel, Order>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.OrderItems, opt => opt.Ignore())
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Beklemede"));

            // CartItemViewModel -> OrderItem (Sepet kalemlerinden sipariş kalemi)
            CreateMap<CartItemViewModel, OrderItem>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UnitPrice, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.Order, opt => opt.Ignore())
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            // ===================== YORUM =====================
            CreateMap<ReviewInputViewModel, ProductReview>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(_ => DateTime.Now));

            // ===================== ÜYELİK (IDENTITY) =====================
            // RegisterViewModel -> AppUser (Yeni üye kaydı)
            CreateMap<RegisterViewModel, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => true))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(_ => DateTime.Now));

            // AppUser -> ProfileViewModel (Profil sayfası)
            CreateMap<AppUser, ProfileViewModel>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
                .ForMember(dest => dest.Roles, opt => opt.Ignore())
                .ForMember(dest => dest.OrderCount, opt => opt.Ignore())
                .ForMember(dest => dest.FavoriteCount, opt => opt.Ignore())
                .ForMember(dest => dest.ReviewCount, opt => opt.Ignore());

            // ProfileViewModel -> AppUser (Profil güncelleme - sadece düzenlenebilir alanlar)
            CreateMap<ProfileViewModel, AppUser>()
                .ForMember(dest => dest.Email, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

            // AppUser -> UserWithRolesViewModel (Admin üye listesi)
            CreateMap<AppUser, UserWithRolesViewModel>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? string.Empty))
                .ForMember(dest => dest.Roles, opt => opt.Ignore())
                .ForMember(dest => dest.OrderCount, opt => opt.Ignore());

            // ===================== ROL =====================
            CreateMap<AppRole, RoleItemViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? string.Empty))
                .ForMember(dest => dest.UserCount, opt => opt.Ignore());

            CreateMap<CreateRoleViewModel, AppRole>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<AppRole, RoleAssignItemViewModel>()
                .ForMember(dest => dest.RoleId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Name ?? string.Empty))
                .ForMember(dest => dest.IsAssigned, opt => opt.Ignore());
        }
    }
}
