using Microsoft.EntityFrameworkCore;
//DB CONTEXT
namespace UrunSatisPortali.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Elektronik", Description = "Telefon, bilgisayar ve aksesuarlar", IsActive = true },
                new Category { Id = 2, CategoryName = "Giyim & Aksesuar", Description = "Günlük giyim ve moda ürünleri", IsActive = true }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    FullName = "Admin Kullanıcı",
                    Email = "admin@portal.com",
                    Password = "123",
                    Role = "Admin"
                }
            );
        }
    }
}