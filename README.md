# Ürün Satış Portalı — ASP.NET Core MVC

**İnternet Programcılığı I Dersi — Vize & Final Proje Ödevi**  
**Öğrenci No Son Rakamı:** `6` (**Ürün Satış Portalı**)

Bu repo, ara sınav (vize) aşamasında temel CRUD, Cookie oturumu ve yönetim paneliyle başlayan **Ürün Satış Portalı** projesinin devamı olarak final isterlerinin tamamını karşılayacak şekilde geliştirilmiş halidir. Amacımız yalnızca ödevi teslim etmek değil, gerçek bir e-ticaret sitesinin hem **müşteri vitrini** hem de **yönetim paneli** tarafını piyasa standartlarında kurgulamaktı.

---

## Nasıl Düşündük? Mimari ve Tasarım Kararları

Projeyi vizeden finale taşırken her parçada "bunu neden böyle yaptık?" sorusuna göre karar verdik:

- **Vize'deki yapıyı sıfırdan bozmak yerine üzerine inşa ettik:** Mevcut git geçmişini koruyarak eksik kalan veya geliştirilmesi gereken bölümleri (gerçek EF Core Migration, ayrı Admin arayüzü, Identity, rol yönetimi, SignalR, AutoMapper, kullanıcı vitrini) ekledik.
- **Generic `IRepository<T>` yerine her varlık için ayrı Repository kullandık:** Başlangıçta tek bir generic `IRepository<T>` vardı; ancak büyüyen bir e-ticaret projesinde her tablonun kendine özgü sorguları oluyor (ör. öne çıkan ürünler, kritik stok, geçerli kupon kontrolü, kullanıcının siparişleri). Bu yüzden `IRepository<T>` / `Repository<T>` sınıflarını kaldırıp **7 bağımsız arayüz ve sınıf çifti** oluşturduk (`IProductRepository`, `ICategoryRepository`, `IOrderRepository`, `IOrderItemRepository`, `IProductReviewRepository`, `IFavoriteRepository`, `ICouponRepository`) ve hepsini `Program.cs` içinde ayrı ayrı Dependency Injection ile kaydettik.
- **Manuel dönüşümler yerine AutoMapper kullandık:** Controller'ların içinde tek tek `model.Name = vm.Name` yazmak hem kodu şişiriyor hem hata yapmaya açık hale getiriyordu. `AutoMapper` kurup tüm `Model ↔ ViewModel` dönüşümlerini tek bir merkezde (`Mapping/MappingProfile.cs`) topladık ve Controller'larda `IMapper` ile `_mapper.Map<Hedef>(kaynak)` kullandık.
- **İki tamamen ayrı arayüz (Vitrin & Admin) tasarladık:** Yönergedeki "Genel ve Yönetici olmak üzere iki farklı arayüz" maddesi için müşteri tarafında modern, ferah bir e-ticaret vitrini (`_Layout.cshtml`); yönetici tarafında ise koyu kenar çubuklu (sidebar), KPI kartlı ve canlı bildirim merkezli ayrı bir yönetim paneli (`_AdminLayout.cshtml`) hazırladık.
- **ASP.NET Core Identity + Cookie yetkilendirme kullandık:** Vizedeki düz metin `Users` tablosu yerine gerçek şifre özetleme (PasswordHash), rol tabanlı erişim (`[Authorize(Roles = "Admin,Manager")]`), profil güncelleme, şifre değiştirme ve `HttpOnly` + `SlidingExpiration` destekli Cookie oturum yönetimine geçtik.
- **SignalR ile gerçek zamanlı (F5'siz) takip ekledik:** Bir e-ticaret yöneticisinin yeni siparişi görmek için sayfayı yenilemesi gerekmemeli. `Hubs/OrderHub.cs` ile mağazadan sipariş verildiğinde admin paneline anlık bildirim ve yeni tablo satırı düşmesini, yeni üye/yorum/kritik stok uyarılarını, aktif ziyaretçi sayacını, mağazaya canlı kampanya duyurusu yayınlamayı ve müşterinin sipariş takip ekranının canlı güncellenmesini sağladık.
- **Türkçe kültür ve para birimi uyumunu çözdük:** `tr-TR` kültüründe ondalık ayraç `,` olduğu için fiyat girişlerinde `.` veya `,` kaynaklı hataları önlemek amacıyla `Helpers/FlexibleDecimalModelBinder.cs` yazdık ve `RequestLocalization` ayarını `tr-TR` olarak sabitledik.
- **Çevrimdışı da sorunsuz çalışacak yerel varlıklar kullandık:** `wwwroot/images/products/` altında 12 gerçek ürün fotoğrafı, `wwwroot/lib/signalr/signalr.min.js` ve `wwwroot/lib/bootstrap-icons/` dosyalarını yerel olarak ekledik; böylece internet bağlantısı olmasa bile görseller, ikonlar ve SignalR istemcisi eksiksiz çalışıyor.
- **İlk açılışta otomatik kurulum (`MigrateAsync` + `DbSeeder`):** Projeyi başka bir bilgisayarda Visual Studio'da F5 ile çalıştıran kişinin SQL'e elle tablo veya veri girmemesi için Code-First Migration'ları ve başlangıç verilerini (roller, test kullanıcıları, kategoriler, ürünler, kuponlar, örnek sipariş ve yorumlar) uygulama açılışında otomatik oluşturduk.

---

## Kullanılan Teknolojiler ve Paketler

- **Framework:** ASP.NET Core MVC (`.NET 10.0`)
- **Veritabanı & ORM:** SQL Server (LocalDB) — `Microsoft.EntityFrameworkCore.SqlServer` `10.0.14`, `Tools` `10.0.14`, `Design` `10.0.14`
- **Üyelik & Yetkilendirme:** `Microsoft.AspNetCore.Identity.EntityFrameworkCore` `10.0.14` + Cookie Authentication
- **Otomatik Mapping:** `AutoMapper` `14.0.0`
- **Gerçek Zamanlı İletişim:** ASP.NET Core SignalR (`OrderHub`, yerel `signalr.min.js`)
- **Ön Yüz (Frontend):** Bootstrap 5, Bootstrap Icons (yerel), jQuery, Fetch API / AJAX, özel CSS/JS (`wwwroot/css/site.css`, `wwwroot/js/site.js`)
- **IDE:** Visual Studio 2022 / 2026

---

## Yönerge İş Paketleri Tablosu (Vize + Final)

| Yapılacak İş Paketi | Ara Sınav | Final | Projedeki Karşılığı |
| :--- | :---: | :---: | :--- |
| Veritabanının tasarımı | ✅ | ✅ | `AppUser`, `AppRole`, `Category`, `Product`, `Order`, `OrderItem`, `ProductReview`, `Favorite`, `Coupon` |
| Model ve ViewModellerin oluşturulması | ✅ | ✅ | `Models/` ve doğrulama kurallı `ViewModels/` (`AccountViewModels`, `StoreViewModels`, `AdminDashboardViewModel`, `RoleViewModels`) |
| Veritabanı bağlantısı ve Migration işlemleri | ✅ | ✅ | SQL Server LocalDB + `Migrations/20261213140215_InitialIdentityAndStoreSchema.cs` + otomatik `MigrateAsync()` |
| Repository yapısının oluşturulması | ✅ | ✅ | 7 bağımsız, generic olmayan Repository arayüzü ve sınıfı (`Repositories/`) |
| Otomatik Mapping (Ek Mimari) | — | ✅ | `AutoMapper` + `Mapping/MappingProfile.cs` + Controller'larda `IMapper` kullanımı |
| Yönetici (Admin) Panelin tasarımı | ✅ | ✅ | Bağımsız `Views/Shared/_AdminLayout.cshtml` (sidebar, topbar, canlı bildirim zili, KPI kartları) |
| Cookie bazlı oturum açma ve yetkilendirme | ✅ | ✅ | `ConfigureApplicationCookie` (`HttpOnly`, `SlidingExpiration`, `RememberMe`, `LoginPath`, `AccessDeniedPath`) |
| Yönetici sayfalarının kodlanması | ✅ | ✅ | Dashboard, Ürün CRUD + görsel yükleme, Kategori CRUD, Sipariş Yönetimi, Yorum Moderasyonu, Kupon Yönetimi |
| En az bir bölümde AJAX metodunun kullanılması | ✅ | ✅ | Sepete ekleme, adet güncelleme, kupon uygulama, favori ekleme/çıkarma, canlı arama, admin durum/stok/vitrin/yorum/kupon/üye aktiflik güncelleme |
| Kullanıcı arayüzünün tasarımı | — | ✅ | `Views/Shared/_Layout.cshtml` — Bootstrap 5 modern vitrin, hero banner, kupon kopyalama, kategori kartları |
| Kullanıcı sayfalarının kodlanması | — | ✅ | Ana sayfa (arama/filtre/sıralama), Ürün Detay + yorum ekleme, Sepetim, Güvenli Ödeme, Favorilerim, Siparişlerim & Canlı Takip, Profilim |
| Yönetici panelinde SignalR kullanımı | — | ✅ | `Hubs/OrderHub.cs` — canlı sipariş, yeni üye, yorum, kritik stok, aktif kullanıcı sayacı, mağazaya canlı duyuru, canlı kargo takibi |
| ASP.Net Identity üyelik sisteminin kurulumu | — | ✅ | `IdentityDbContext<AppUser, AppRole, string>` — Kayıt Ol, Giriş Yap, Çıkış Yap, Profil & Şifre Değiştirme |
| Rol (yetki) yönetimi | — | ✅ | `RoleController` — yeni rol ekleme/silme, üyelere çoklu rol atama (`Admin`, `Manager`, `Customer` ve özel roller) |
| Proje kodlarının GitHub platformunda güncellenmesi | ✅ | ✅ | Mevcut repo geçmişi korunarak güncellendi |

---

## Repository Katmanı (`Repositories/`)

Generic `IRepository<T>` kaldırılarak her varlık için ayrı arayüz ve sınıf oluşturuldu:

| Arayüz | Uygulama Sınıfı | Varlığa Özel Metotlar |
| :--- | :--- | :--- |
| `IProductRepository` | `ProductRepository` | `GetActiveWithCategoryAsync`, `GetFeaturedAsync`, `GetLowStockAsync` |
| `ICategoryRepository` | `CategoryRepository` | `GetActiveOrderedAsync`, `NameExistsAsync` |
| `IOrderRepository` | `OrderRepository` | `GetWithItemsAsync`, `GetByUserAsync`, `GetByStatusAsync` |
| `IOrderItemRepository` | `OrderItemRepository` | `IsProductSoldAsync`, `GetSoldQuantityAsync` |
| `IProductReviewRepository` | `ProductReviewRepository` | `GetApprovedByProductAsync`, `GetRecentAsync` |
| `IFavoriteRepository` | `FavoriteRepository` | `IsFavoriteAsync`, `GetProductIdsByUserAsync` |
| `ICouponRepository` | `CouponRepository` | `GetValidByCodeAsync`, `GetActiveAsync` |

---

## AutoMapper Eşlemeleri (`Mapping/MappingProfile.cs`)

| Kaynak | Hedef | Kullanıldığı Yer |
| :--- | :--- | :--- |
| `Product` ↔ `ProductFormViewModel` | Ürün ekleme ve düzenleme formları | `AdminController` |
| `Product` → `CartItemViewModel` | Sepete ürün ekleme | `CartController` |
| `Category` ↔ `CategoryFormViewModel` | Kategori ekleme ve düzenleme | `CategoriesController` |
| `Coupon` ↔ `CouponFormViewModel` | İndirim kuponu oluşturma | `AdminController` |
| `CheckoutViewModel` → `Order` | Teslimat formundan sipariş oluşturma | `CartController` |
| `CartItemViewModel` → `OrderItem` | Sepet kalemlerinden sipariş kalemi | `CartController` |
| `ReviewInputViewModel` → `ProductReview` | Ürüne yorum ve puan ekleme | `ProductController` |
| `RegisterViewModel` → `AppUser` | Yeni üye kaydı | `AccountController` |
| `AppUser` ↔ `ProfileViewModel` | Profil görüntüleme ve güncelleme | `AccountController` |
| `AppUser` → `UserWithRolesViewModel` | Admin üye listesi | `RoleController` |
| `AppRole` → `RoleItemViewModel` / `RoleAssignItemViewModel` | Rol listesi ve rol atama | `RoleController` |
| `CreateRoleViewModel` → `AppRole` | Yeni rol oluşturma | `RoleController` |

---

## SignalR Canlı Özellikler (`Hubs/OrderHub.cs`)

- **Yeni Sipariş Bildirimi (`ReceiveNewOrder`):** Müşteri siparişi onayladığı anda Admin panelinde toast bildirimi çıkar, bildirim zili ve KPI sayaçları artar, yeni sipariş satırı tablonun en üstüne F5 atmadan eklenir.
- **Canlı Aktivite Akışı (`ReceiveAdminActivity`):** Yeni üye kaydı, yeni ürün yorumu, kritik stok uyarısı (≤ 3 adet) ve bağlantı testi anlık olarak yönetici akışına düşer.
- **Aktif Ziyaretçi Sayacı (`ReceiveActiveUserCount`):** Bağlı aktif oturum sayısı yönetim paneli üst barında canlı gösterilir.
- **Mağazaya Canlı Duyuru (`SendStoreAnnouncement`):** Yönetici, modal üzerinden mağazada gezinen tüm kullanıcılara anlık kampanya/indirim duyurusu gönderebilir.
- **Canlı Sipariş Durum Takibi (`ReceiveOrderStatusChanged`):** Admin sipariş durumunu (`Beklemede` → `Hazırlanıyor` → `Kargoya Verildi` → `Teslim Edildi`) değiştirdiğinde müşterinin açık takip ekranındaki adım çubuğu sayfa yenilenmeden ilerler.

---

## Proje Klasör Yapısı

```text
ASP.NET Core Web Uygulaması (Model-Görünüm-Denetleyici)/
├── Controllers/       # Account, Admin, Cart, Categories, Favorite, Home, Order, Product, Role
├── Data/              # DbSeeder (otomatik Migration, roller, ürünler, kuponlar, örnek siparişler)
├── Helpers/           # FlexibleDecimalModelBinder (tr-TR virgül/nokta ondalık uyumu)
├── Hubs/              # OrderHub (SignalR gerçek zamanlı bildirim ve duyuru merkezi)
├── Mapping/           # MappingProfile (AutoMapper tüm Model <-> ViewModel eşlemeleri)
├── Migrations/        # EF Core Code-First Migration dosyaları
├── Models/            # AppDbContext, AppUser, AppRole, Category, Product, Order, OrderItem, ProductReview, Favorite, Coupon
├── Repositories/      # 7 bağımsız repository arayüzü ve uygulaması
├── ViewModels/        # AccountViewModels, StoreViewModels, AdminDashboardViewModel, RoleViewModels
├── Views/             # Müşteri vitrini (_Layout.cshtml) ve Yönetim Paneli (_AdminLayout.cshtml) sayfaları
└── wwwroot/           # CSS, JS, gerçek ürün fotoğrafları (images/products), yerel Bootstrap Icons ve SignalR
```

---

## Hazır Test Hesapları ve Kuponlar (`DbSeeder`)

Uygulama ilk kez açıldığında aşağıdaki hesaplar, 6 kategori, 12 ürün, örnek değerlendirmeler ve siparişler otomatik olarak oluşturulur:

| Rol | E-posta | Şifre | Yetki Kapsamı |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@portal.com` | `123` | Tüm yönetim paneli + Rol ve Üye yetkilendirme |
| **Manager** | `yonetici@portal.com` | `123` | Ürün, kategori, sipariş, yorum ve kupon yönetimi |
| **Customer** | `musteri@portal.com` | `123` | Alışveriş, favoriler, yorum ve sipariş takibi |

> **Giriş sayfasında** hızlı test için tek tıkla **Admin / Manager / Müşteri** doldurma butonları bulunur.

**Aktif İndirim Kuponları:**
- `HOSGELDIN10` — Tüm ürünlerde %10 indirim (alt limit yok)
- `FINAL20` — 2.000 ₺ ve üzeri alışverişlerde %20 indirim
- `TEKNOLOJI5` — 500 ₺ ve üzeri alışverişlerde %5 indirim

---

## Visual Studio ile Çalıştırma

1. Depoyu klonlayın veya indirin.
2. `ASP.NET Core Web Uygulaması (Model-Görünüm-Denetleyici).slnx` dosyasını **Visual Studio 2022 / 2026** ile açın.
3. `appsettings.json` içindeki SQL Server LocalDB bağlantı dizesi varsayılan olarak hazırdır:
   `Server=(localdb)\mssqllocaldb;Database=UrunSatisPortaliFinalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
4. **F5** (veya `Ctrl + F5`) ile projeyi başlatın. Veritabanı Migration'ı ve başlangıç verileri otomatik uygulanır.

---

## Vize'den Final'e Özet Gelişim

1. İlk aşamada (`3faa417`, `3ea552a`, `884cf9d`, `c2d95a1`) temel proje, kategoriler, ürün ekleme/düzenleme, Cookie giriş ve basit sepet yapısı kuruldu.
2. Final aşamasında bu yapının üzerine **ASP.NET Core Identity**, **Rol (Yetki) Yönetimi**, **SignalR canlı bildirim merkezi**, **AutoMapper**, **7 ayrı Repository**, **gerçek ürün fotoğrafları**, **modern e-ticaret vitrini**, **ayrı `_AdminLayout` yönetim paneli**, **ürün yorumları**, **favoriler**, **indirim kuponları**, **canlı sipariş takibi** ve **gerçek EF Core Code-First Migration** eklendi.
