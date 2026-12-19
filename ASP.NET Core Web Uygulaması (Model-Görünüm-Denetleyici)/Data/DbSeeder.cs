using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            // Code-First Migration'ları otomatik uygula
            await context.Database.MigrateAsync();

            // 1. ROLLERİN OLUŞTURULMASI
            var roles = new List<(string Name, string Description)>
            {
                ("Admin", "Sistem üzerindeki tüm yönetim, ürün, sipariş, üye ve rol işlemlerine tam yetkilidir."),
                ("Manager", "Ürün, kategori, kupon, yorum ve sipariş süreçlerini yönetebilir."),
                ("Customer", "Mağazadan alışveriş yapabilen, favori ve ürün değerlendirmesi ekleyebilen standart üye.")
            };

            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r.Name))
                {
                    await roleManager.CreateAsync(new AppRole
                    {
                        Name = r.Name,
                        Description = r.Description,
                        CreatedDate = DateTime.Now
                    });
                }
            }

            // 2. VARSAYILAN KULLANICILARIN OLUŞTURULMASI
            var adminUser = await userManager.FindByEmailAsync("admin@portal.com");
            if (adminUser == null)
            {
                adminUser = new AppUser
                {
                    UserName = "admin@portal.com",
                    Email = "admin@portal.com",
                    FullName = "Sistem Yöneticisi",
                    PhoneNumber = "0555 100 10 10",
                    City = "İstanbul",
                    Address = "Teknopark Bulvarı No:1 Yönetim Merkezi",
                    EmailConfirmed = true,
                    IsActive = true
                };
                var res = await userManager.CreateAsync(adminUser, "123");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            var managerUser = await userManager.FindByEmailAsync("yonetici@portal.com");
            if (managerUser == null)
            {
                managerUser = new AppUser
                {
                    UserName = "yonetici@portal.com",
                    Email = "yonetici@portal.com",
                    FullName = "Zeynep Kaya (Mağaza Yöneticisi)",
                    PhoneNumber = "0555 200 20 20",
                    City = "Ankara",
                    Address = "Çankaya Tunalı Hilmi Cad. No:88",
                    EmailConfirmed = true,
                    IsActive = true
                };
                var res = await userManager.CreateAsync(managerUser, "123");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(managerUser, "Manager");
                }
            }

            var customerUser = await userManager.FindByEmailAsync("musteri@portal.com");
            if (customerUser == null)
            {
                customerUser = new AppUser
                {
                    UserName = "musteri@portal.com",
                    Email = "musteri@portal.com",
                    FullName = "Ahmet Yılmaz",
                    PhoneNumber = "0532 444 55 66",
                    City = "İstanbul",
                    Address = "Kadıköy Moda Caddesi No:42 Daire:5",
                    EmailConfirmed = true,
                    IsActive = true
                };
                var res = await userManager.CreateAsync(customerUser, "123");
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(customerUser, "Customer");
                }
            }

            // 3. KATEGORİLERİN EKLENMESİ
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new() { CategoryName = "Bilgisayar & Tablet", Description = "Dizüstü bilgisayarlar, oyuncu laptopları ve yeni nesil tabletler", IconClass = "bi-laptop", DisplayOrder = 1, IsActive = true },
                    new() { CategoryName = "Telefon & Aksesuar", Description = "Akıllı telefonlar, hızlı şarj cihazları ve taşınabilir güç kaynakları", IconClass = "bi-phone", DisplayOrder = 2, IsActive = true },
                    new() { CategoryName = "Ses & Kulaklık", Description = "Kablosuz gürültü engelleyici kulaklıklar ve stüdyo ses ekipmanları", IconClass = "bi-headphones", DisplayOrder = 3, IsActive = true },
                    new() { CategoryName = "Akıllı Ev & Yaşam", Description = "Kablosuz süpürgeler, kahve makineleri ve ev teknolojileri", IconClass = "bi-house-gear", DisplayOrder = 4, IsActive = true },
                    new() { CategoryName = "Oyun & Konsol", Description = "Yeni nesil oyun konsolları, kontrolcüler ve oyuncu ekipmanları", IconClass = "bi-controller", DisplayOrder = 5, IsActive = true },
                    new() { CategoryName = "Spor & Giyim", Description = "Günlük spor ayakkabılar, antrenman ve yaşam ürünleri", IconClass = "bi-bag-check", DisplayOrder = 6, IsActive = true }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // 4. ÜRÜNLERİN EKLENMESİ
            if (!await context.Products.AnyAsync())
            {
                var cats = await context.Categories.ToDictionaryAsync(c => c.CategoryName, c => c.Id);

                var products = new List<Product>
                {
                    new()
                    {
                        Name = "Apple MacBook Pro 14\" M4 16GB 512GB SSD",
                        Brand = "Apple",
                        SKU = "USP-LAP-001",
                        CategoryId = cats["Bilgisayar & Tablet"],
                        Price = 74999m,
                        OldPrice = 81999m,
                        Stock = 12,
                        ImageUrl = "/images/products/macbook-pro.jpg",
                        ShortDescription = "M4 çip, Liquid Retina XDR ekran ve 24 saate kadar pil ömrü.",
                        Description = "Apple M4 işlemcisiyle profesyonel yazılım geliştirme, video kurgu ve tasarım işlerinde olağanüstü hız sunar. 14.2 inç Liquid Retina XDR ekran, 120Hz ProMotion teknolojisi ve MagSafe 3 hızlı şarj desteği ile kutusundan çıkar.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "ASUS ROG Zephyrus G16 RTX 4070 OLED",
                        Brand = "ASUS",
                        SKU = "USP-LAP-002",
                        CategoryId = cats["Bilgisayar & Tablet"],
                        Price = 68499m,
                        OldPrice = 73999m,
                        Stock = 4,
                        ImageUrl = "/images/products/asus-rog-laptop.jpg",
                        ShortDescription = "240Hz ROG Nebula OLED ekran, RTX 4070 GPU ve ince alüminyum kasa.",
                        Description = "Hem AAA oyunlar hem de 3D render süreçleri için tasarlanan ultra ince alüminyum gövde, 240Hz 0.2ms OLED panel ve sıvı metal soğutma mimarisi ile maksimum performans.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Apple iPad Air 11\" M2 Wi-Fi 256GB",
                        Brand = "Apple",
                        SKU = "USP-TAB-003",
                        CategoryId = cats["Bilgisayar & Tablet"],
                        Price = 27999m,
                        OldPrice = null,
                        Stock = 18,
                        ImageUrl = "/images/products/ipad-air.jpg",
                        ShortDescription = "M2 çip gücü, Apple Pencil Pro uyumu ve hafif taşınabilir tasarım.",
                        Description = "Not alma, çizim, çoklu görev ve medya tüketimi için ideal 11 inç Liquid Retina ekran, Touch ID güç düğmesi ve Wi-Fi 6E bağlantı hızı.",
                        IsFeatured = false,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "iPhone 16 Pro 256GB Çöl Titanyumu",
                        Brand = "Apple",
                        SKU = "USP-PHN-004",
                        CategoryId = cats["Telefon & Aksesuar"],
                        Price = 82999m,
                        OldPrice = 86999m,
                        Stock = 9,
                        ImageUrl = "/images/products/iphone-16-pro.jpg",
                        ShortDescription = "A18 Pro çip, Kamera Denetimi butonu ve 4K 120 fps Dolby Vision.",
                        Description = "5. sınıf titanyum tasarım, 48 MP Fusion ana kamera, 5 kat optik zoom telefoto lens ve tüm gün süren gelişmiş batarya performansı.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Samsung Galaxy S24 Ultra 512GB",
                        Brand = "Samsung",
                        SKU = "USP-PHN-005",
                        CategoryId = cats["Telefon & Aksesuar"],
                        Price = 69999m,
                        OldPrice = 75499m,
                        Stock = 7,
                        ImageUrl = "/images/products/samsung-s24-ultra.jpg",
                        ShortDescription = "Galaxy AI yapay zeka özellikleri, dahili S-Pen ve 200MP kamera.",
                        Description = "Titanyum çerçeve, yansıma önleyici Corning Gorilla Armor ekran, Snapdragon 8 Gen 3 işlemci ve canlı çeviri destekli Galaxy AI ekosistemi.",
                        IsFeatured = false,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Anker Prime 20.000mAh 200W Powerbank",
                        Brand = "Anker",
                        SKU = "USP-ACC-006",
                        CategoryId = cats["Telefon & Aksesuar"],
                        Price = 4799m,
                        OldPrice = 5499m,
                        Stock = 25,
                        ImageUrl = "/images/products/anker-powerbank.jpg",
                        ShortDescription = "Aynı anda iki dizüstü bilgisayarı şarj edebilen akıllı ekranlı güç bankası.",
                        Description = "Toplam 200W çıkış gücü, gerçek zamanlı watt/süre gösteren akıllı OLED bilgi ekranı ve uçuş güvenliği onaylı yüksek yoğunluklu hücreler.",
                        IsFeatured = false,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Sony WH-1000XM5 Kablosuz ANC Kulaklık",
                        Brand = "Sony",
                        SKU = "USP-AUD-007",
                        CategoryId = cats["Ses & Kulaklık"],
                        Price = 13499m,
                        OldPrice = 15299m,
                        Stock = 15,
                        ImageUrl = "/images/products/sony-wh1000xm5.jpg",
                        ShortDescription = "Sektör lideri 8 mikrofonlu aktif gürültü engelleme ve 30 saat pil.",
                        Description = "Çift işlemcili gürültü engelleme mimarisi, LDAC yüksek çözünürlüklü ses aktarımı, çoklu cihaz bağlantısı ve 3 dakikalık şarjla 3 saat kullanım.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Apple AirPods Pro (2. Nesil) USB-C",
                        Brand = "Apple",
                        SKU = "USP-AUD-008",
                        CategoryId = cats["Ses & Kulaklık"],
                        Price = 9899m,
                        OldPrice = 10999m,
                        Stock = 22,
                        ImageUrl = "/images/products/airpods-pro.jpg",
                        ShortDescription = "H2 çip, Adaptif Ses, Şeffaf Mod ve kişiselleştirilmiş uzamsal ses.",
                        Description = "Toza, tere ve suya dayanıklı (IP54) MagSafe USB-C şarj kutusu, konuşma farkındalığı özelliği ve yüksek kaliteli bas tepkisi.",
                        IsFeatured = false,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Dyson V15 Detect Absolute Kablosuz Süpürge",
                        Brand = "Dyson",
                        SKU = "USP-HOM-009",
                        CategoryId = cats["Akıllı Ev & Yaşam"],
                        Price = 28499m,
                        OldPrice = 31999m,
                        Stock = 3,
                        ImageUrl = "/images/products/dyson-v15.jpg",
                        ShortDescription = "Görünmeyen tozları ortaya çıkaran ışıklı başlık ve piezo sensör.",
                        Description = "240 AW emiş gücü, partikül boyutunu LCD ekranda anlık raporlayan akustik sensör ve 60 dakikaya varan kesintisiz çalışma süresi.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "DeLonghi Magnifica S Tam Otomatik Espresso Makinesi",
                        Brand = "DeLonghi",
                        SKU = "USP-HOM-010",
                        CategoryId = cats["Akıllı Ev & Yaşam"],
                        Price = 21999m,
                        OldPrice = 24999m,
                        Stock = 11,
                        ImageUrl = "/images/products/philips-espresso.jpg",
                        ShortDescription = "%100 seramik öğütücülü, 12 farklı kahve çeşidi hazırlayan kahve makinesi.",
                        Description = "Saniyeler içinde temizlenen borusuz LatteGo süt sistemi, 4 farklı kullanıcı profili hafızası ve dokunmatik renkli ekran.",
                        IsFeatured = false,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Sony PlayStation 5 Slim 1TB Digital & DualSense",
                        Brand = "Sony",
                        SKU = "USP-GAM-011",
                        CategoryId = cats["Oyun & Konsol"],
                        Price = 24999m,
                        OldPrice = 27499m,
                        Stock = 2,
                        ImageUrl = "/images/products/ps5-slim.jpg",
                        ShortDescription = "4K 120Hz oyun deneyimi, ultra hızlı 1TB SSD ve dokunsal geri bildirim.",
                        Description = "Yeni ince kasa tasarımı, Tempest 3D AudioTech ses motoru, ışın izleme (Ray Tracing) teknolojisi ve adaptif tetikli DualSense kablosuz kol.",
                        IsFeatured = true,
                        IsActive = true
                    },
                    new()
                    {
                        Name = "Nike Air Zoom Pegasus 41 Koşu Ayakkabısı",
                        Brand = "Nike",
                        SKU = "USP-SPR-012",
                        CategoryId = cats["Spor & Giyim"],
                        Price = 5299m,
                        OldPrice = 5999m,
                        Stock = 30,
                        ImageUrl = "/images/products/nike-air-zoom.jpg",
                        ShortDescription = "Çift Air Zoom birimi ve ReactX köpük ile yüksek enerji dönüşümü.",
                        Description = "Nefes alabilen özel geliştirilmiş file üst yüzey, hafifletilmiş orta taban ve hem asfalt koşularında hem günlük kullanımda üstün konfor.",
                        IsFeatured = false,
                        IsActive = true
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
            else
            {
                var svgProducts = await context.Products
                    .Where(p => p.ImageUrl != null && p.ImageUrl.EndsWith(".svg"))
                    .ToListAsync();

                if (svgProducts.Any())
                {
                    foreach (var p in svgProducts)
                    {
                        p.ImageUrl = p.ImageUrl![..^4] + ".jpg";
                    }
                    await context.SaveChangesAsync();
                }
            }

            // 5. İNDİRİM KUPONLARI
            if (!await context.Coupons.AnyAsync())
            {
                await context.Coupons.AddRangeAsync(
                    new Coupon
                    {
                        Code = "HOSGELDIN10",
                        Description = "Yeni üyelere özel tüm ürünlerde %10 anında indirim!",
                        DiscountPercent = 10,
                        MinOrderAmount = 0,
                        ExpiryDate = DateTime.Now.AddMonths(6),
                        IsActive = true
                    },
                    new Coupon
                    {
                        Code = "FINAL20",
                        Description = "2.000 ₺ ve üzeri alışverişlerde %20 süper final indirimi!",
                        DiscountPercent = 20,
                        MinOrderAmount = 2000m,
                        ExpiryDate = DateTime.Now.AddMonths(6),
                        IsActive = true
                    },
                    new Coupon
                    {
                        Code = "TEKNOLOJI5",
                        Description = "500 ₺ ve üzeri sepetlerde ekstra %5 indirim!",
                        DiscountPercent = 5,
                        MinOrderAmount = 500m,
                        ExpiryDate = DateTime.Now.AddMonths(3),
                        IsActive = true
                    }
                );
                await context.SaveChangesAsync();
            }

            // 6. ÖRNEK MÜŞTERİ DEĞERLENDİRMELERİ VE SİPARİŞLER
            var allProducts = await context.Products.OrderBy(p => p.Id).ToListAsync();
            if (!await context.ProductReviews.AnyAsync() && allProducts.Count >= 4 && customerUser != null)
            {
                await context.ProductReviews.AddRangeAsync(
                    new ProductReview
                    {
                        ProductId = allProducts[0].Id,
                        AppUserId = customerUser.Id,
                        UserFullName = customerUser.FullName,
                        Rating = 5,
                        Comment = "Visual Studio ve Docker projelerimde fan sesi bile duymadan çalışıyorum. Ekran kalitesi ve pil süresi muazzam, kargo da çok hızlıydı.",
                        IsApproved = true,
                        CreatedDate = DateTime.Now.AddDays(-5)
                    },
                    new ProductReview
                    {
                        ProductId = allProducts[6].Id,
                        AppUserId = customerUser.Id,
                        UserFullName = customerUser.FullName,
                        Rating = 5,
                        Comment = "Gürültü engelleme performansı gerçekten rakipsiz. Ofiste ve toplu taşımada dış dünyayı tamamen kapatıyor.",
                        IsApproved = true,
                        CreatedDate = DateTime.Now.AddDays(-3)
                    },
                    new ProductReview
                    {
                        ProductId = allProducts[3].Id,
                        AppUserId = managerUser?.Id,
                        UserFullName = "Zeynep Kaya",
                        Rating = 4,
                        Comment = "Kamera kalitesi ve titanyum hissiyatı çok başarılı. Hızlı teslimat için teşekkürler.",
                        IsApproved = true,
                        CreatedDate = DateTime.Now.AddDays(-1)
                    }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Orders.AnyAsync() && allProducts.Count >= 8 && customerUser != null)
            {
                var order1 = new Order
                {
                    OrderNumber = "USP-20261208-1042",
                    AppUserId = customerUser.Id,
                    CustomerName = customerUser.FullName,
                    CustomerEmail = customerUser.Email!,
                    CustomerPhone = customerUser.PhoneNumber,
                    ShippingCity = "İstanbul",
                    ShippingAddress = customerUser.Address ?? "Kadıköy Moda Caddesi No:42 Daire:5",
                    PaymentMethod = "Kredi / Banka Kartı",
                    SubTotal = allProducts[6].Price + allProducts[5].Price,
                    ShippingFee = 0,
                    DiscountAmount = 0,
                    TotalAmount = allProducts[6].Price + allProducts[5].Price,
                    Status = "Teslim Edildi",
                    OrderDate = DateTime.Now.AddDays(-4),
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductId = allProducts[6].Id, ProductName = allProducts[6].Name, Quantity = 1, UnitPrice = allProducts[6].Price },
                        new() { ProductId = allProducts[5].Id, ProductName = allProducts[5].Name, Quantity = 1, UnitPrice = allProducts[5].Price }
                    }
                };

                var sub2 = allProducts[7].Price;
                var disc2 = Math.Round(sub2 * 0.10m, 2);
                var order2 = new Order
                {
                    OrderNumber = "USP-20261212-2089",
                    AppUserId = customerUser.Id,
                    CustomerName = customerUser.FullName,
                    CustomerEmail = customerUser.Email!,
                    CustomerPhone = customerUser.PhoneNumber,
                    ShippingCity = "İstanbul",
                    ShippingAddress = customerUser.Address ?? "Kadıköy Moda Caddesi No:42 Daire:5",
                    PaymentMethod = "Kredi / Banka Kartı",
                    CouponCode = "HOSGELDIN10",
                    SubTotal = sub2,
                    ShippingFee = 0,
                    DiscountAmount = disc2,
                    TotalAmount = sub2 - disc2,
                    Status = "Kargoya Verildi",
                    OrderDate = DateTime.Now.AddDays(-1),
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductId = allProducts[7].Id, ProductName = allProducts[7].Name, Quantity = 1, UnitPrice = allProducts[7].Price }
                    }
                };

                var order3 = new Order
                {
                    OrderNumber = "USP-20261213-3115",
                    CustomerName = "Elif Demir",
                    CustomerEmail = "elif.demir@ornek.com",
                    CustomerPhone = "0544 333 22 11",
                    ShippingCity = "İzmir",
                    ShippingAddress = "Karşıyaka Bostanlı Mah. Cemal Gürsel Cad. No:112",
                    PaymentMethod = "Kapıda Ödeme",
                    SubTotal = allProducts[11].Price,
                    ShippingFee = 0,
                    DiscountAmount = 0,
                    TotalAmount = allProducts[11].Price,
                    Status = "Beklemede",
                    OrderDate = DateTime.Now.AddHours(-2),
                    OrderItems = new List<OrderItem>
                    {
                        new() { ProductId = allProducts[11].Id, ProductName = allProducts[11].Name, Quantity = 1, UnitPrice = allProducts[11].Price }
                    }
                };

                await context.Orders.AddRangeAsync(order1, order2, order3);
                await context.SaveChangesAsync();
            }
        }
    }
}
