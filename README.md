# Dosya Yönetim Portalı

Drive, Dropbox ve OneDrive'dan esinlenen; üyelerin dosyalarını klasörlerde saklayıp yükleyebildiği, indirebildiği ve link ya da kişi bazında paylaşabildiği, yönetici panelinin SignalR ile canlı güncellendiği bir ASP.NET Core MVC web portalı.

![.NET 7](https://img.shields.io/badge/.NET-7.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Code--First-CC2927?logo=microsoftsqlserver&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-7.0-68217A)
![Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-0078D4)
![SignalR](https://img.shields.io/badge/SignalR-7.0-0078D4)
![Bootstrap 4.6](https://img.shields.io/badge/Bootstrap-4.6-7952B3?logo=bootstrap&logoColor=white)

[![YouTube](https://img.shields.io/badge/YouTube-Tan%C4%B1t%C4%B1m%20Videosu-FF0000?logo=youtube&logoColor=white)](https://youtu.be/Vz5s1-HV_nQ)

<p align="center">
  <a href="docs/img/dosyalarim.png"><img src="docs/img/dosyalarim.png" width="49%" alt="Üye paneli: Dosyalarım"></a>
  <a href="docs/img/signalr.png"><img src="docs/img/signalr.png" width="49%" alt="Yönetim paneli: SignalR ile canlı güncelleme"></a>
</p>

## Tanıtım videosu

[![Dosya Yönetim Portalı – Tanıtım Videosu](https://img.youtube.com/vi/Vz5s1-HV_nQ/maxresdefault.jpg)](https://youtu.be/Vz5s1-HV_nQ)

▶ [Tanıtım videosunu YouTube'da izleyin (4:30)](https://youtu.be/Vz5s1-HV_nQ)

## İçindekiler

- [Yönergedeki iş paketleri](#yönergedeki-iş-paketleri)
- [Özellikler](#özellikler)
  - [Genel arayüz](#genel-arayüz)
  - [Üye arayüzü](#üye-arayüzü)
  - [Yönetici paneli](#yönetici-paneli)
- [Mimari](#mimari)
- [Veritabanı](#veritabanı)
- [Proje yapısı](#proje-yapısı)
- [Kurulum](#kurulum)
- [Demo hesapları](#demo-hesapları)
- [Ayarlar](#ayarlar)
- [Kullanılan paketler](#kullanılan-paketler)
- [Geliştirici](#geliştirici)

## Yönergedeki iş paketleri

| İş paketi | Dönem | Projede nerede | Kısa açıklama |
|---|:-:|---|---|
| Veritabanının tasarımı | Vize + Final | [Models/](DosyaPortali/Models), [AppDbContext.cs](DosyaPortali/Models/AppDbContext.cs) | Identity tabloları + `Folders`, `FileItems`, `SharedFiles`, `FileTypes`; 5 ilişki (2'si Restrict). [ER diyagramı](#veritabanı) |
| Model ve ViewModel'lerin oluşturulması | Vize + Final | [Models/](DosyaPortali/Models), [ViewModels/](DosyaPortali/ViewModels), [MapProfile.cs](DosyaPortali/Mapping/MapProfile.cs) | Varlıklar `BaseEntity`'den, ekran modelleri `BaseModel`'den türer; dönüşüm AutoMapper ile |
| Veritabanı bağlantısı ve Migration | Vize + Final | [appsettings.json](DosyaPortali/appsettings.json), [Program.cs](DosyaPortali/Program.cs), [Migrations/](DosyaPortali/Migrations), [SeedData.cs](DosyaPortali/Models/SeedData.cs) | Code-First; tek `m1` migration'ı tabloları, ilişkileri ve örnek verileri kurar |
| Repository yapısı | Vize + Final | [GenericRepository.cs](DosyaPortali/Repositories/GenericRepository.cs), [Repositories/](DosyaPortali/Repositories) | `GenericRepository<T>` + her varlık için repository; controller'lar DbContext'e doğrudan erişmez |
| Yönetici (Admin) panelinin tasarımı | Vize + Final | [_LayoutAdmin.cshtml](DosyaPortali/Views/Shared/_LayoutAdmin.cshtml), [_SideNav.cshtml](DosyaPortali/Views/Shared/_SideNav.cshtml), [Admin/Index.cshtml](DosyaPortali/Views/Admin/Index.cshtml) | SB Admin 2 teması (Bootstrap 4.6), dashboard kartları |
| Cookie bazlı oturum açma ve yetkilendirme | Vize + Final | [Program.cs](DosyaPortali/Program.cs) (`ConfigureApplicationCookie`), [HomeController.cs](DosyaPortali/Controllers/HomeController.cs) | Identity oturumu çerezle tutar; `[Authorize]` ve `[Authorize(Roles = "Admin")]` |
| Yönetici sayfalarının kodlanması | Vize + Final | [FolderController](DosyaPortali/Controllers/FolderController.cs), [FileItemController](DosyaPortali/Controllers/FileItemController.cs), [FileTypeController](DosyaPortali/Controllers/FileTypeController.cs), [UserController](DosyaPortali/Controllers/UserController.cs), [RoleController](DosyaPortali/Controllers/RoleController.cs) | Klasör, dosya, dosya türü, üye ve yetki yönetimi |
| En az bir bölümde AJAX | Vize + Final | [FileTypeController.cs](DosyaPortali/Controllers/FileTypeController.cs), [FileType/Index.cshtml](DosyaPortali/Views/FileType/Index.cshtml) | Dosya türleri sayfa yenilenmeden listelenir, eklenir, düzenlenir, silinir (jQuery `$.ajax`, JSON) |
| Kodların GitHub'a yüklenmesi | Vize + Final | [Commit geçmişi](https://github.com/OzanAkay/DosyaPortal--OzanAKAY/commits/main) | Her aşama ayrı commit |
| ASP.NET Identity üyelik sistemi | Final | [AppUser.cs](DosyaPortali/Models/AppUser.cs), [AppRole.cs](DosyaPortali/Models/AppRole.cs), [Program.cs](DosyaPortali/Program.cs), [ErrorDescription.cs](DosyaPortali/Localisation/ErrorDescription.cs) | `IdentityDbContext`, `UserManager`, `SignInManager`; 3 hatalı girişte kilit, Türkçe hata mesajları |
| Rol (yetki) yönetimi | Final | [RoleController.cs](DosyaPortali/Controllers/RoleController.cs), [UserController.cs](DosyaPortali/Controllers/UserController.cs) (`UserRole`), [UserRole.cshtml](DosyaPortali/Views/User/UserRole.cshtml) | Yetki ekle/sil, üyeye yetki ver/kaldır |
| Kullanıcı arayüzünün tasarımı | Final | [_LayoutUser.cshtml](DosyaPortali/Views/Shared/_LayoutUser.cshtml), [_SideNavUser.cshtml](DosyaPortali/Views/Shared/_SideNavUser.cshtml), [Home/Index.cshtml](DosyaPortali/Views/Home/Index.cshtml) | Yönetim panelinden ayrı, yeşil menülü üye arayüzü; kota göstergesi; herkese açık tanıtım sayfası |
| Kullanıcı sayfalarının kodlanması | Final | [PanelController.cs](DosyaPortali/Controllers/PanelController.cs), [Views/Panel/](DosyaPortali/Views/Panel) | Dosyalarım, klasörler, yükleme + kota, çöp kutusu, yıldız, arama, son dosyalar, paylaşım, profil; her işlemde sahiplik kontrolü |
| Yönetici panelinde SignalR | Final | [GeneralHub.cs](DosyaPortali/Hubs/GeneralHub.cs), [Admin/Index.cshtml](DosyaPortali/Views/Admin/Index.cshtml), [signalr.js](DosyaPortali/wwwroot/js/signalr.js) | Dosya/klasör/üye işlemlerinde dashboard sayfa yenilenmeden güncellenir |

Yönergenin genel kuralları: Visual Studio 2022, ASP.NET Core MVC (.NET 7), SQL Server, Code-First, Repository deseni, Bootstrap 4 ve üzeri (SB Admin 2 = Bootstrap 4.6), sayfalar arası görsel uyum, iki ayrı arayüz (genel/üye ve yönetici), üyelik ve yetkilendirme, piyasa örneklerinden (Drive, Dropbox, OneDrive) alınan özellikler: klasörler, yükleme/indirme, çöp kutusu, yıldızlı ve son dosyalar, arama, kota, link ve kişiye paylaşım.

## Özellikler

### Genel arayüz

- Tanıtım sayfası: portalın özellikleri, Giriş Yap / Kayıt Ol (giriş yapmışsa "Dosyalarıma Git")
- Üye kaydı (fotoğraflı), giriş, çıkış; 3 hatalı parolada hesap 3 dakika kilitlenir
- Paylaşım linki sayfası (`/Home/Share/{token}`): giriş yapmadan dosya bilgisi ve indirme
- Yetkisiz erişimde "Erişim Engellendi" sayfası

<table>
  <tr>
    <td width="50%"><a href="docs/img/tanitim.png"><img src="docs/img/tanitim.png" alt="Tanıtım sayfası"></a><br><sub>Herkese açık tanıtım sayfası</sub></td>
    <td width="50%"><a href="docs/img/giris.png"><img src="docs/img/giris.png" alt="Giriş"></a><br><sub>Üye girişi (Identity, çerez tabanlı oturum)</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/paylasim-sayfasi.png"><img src="docs/img/paylasim-sayfasi.png" alt="Paylaşım sayfası"></a><br><sub>Paylaşım linkiyle açılan, giriş gerektirmeyen indirme sayfası</sub></td>
    <td width="50%"><a href="docs/img/erisim-engellendi.png"><img src="docs/img/erisim-engellendi.png" alt="Erişim engellendi"></a><br><sub>Üye, yönetim sayfasına girmeye çalışınca</sub></td>
  </tr>
</table>

### Üye arayüzü

Admin ve Uye rolündeki herkes yalnız kendi dosyalarını görür; başkasının dosyasına Id ile erişim her işlemde engellenir.

- **Dosyalarım:** klasör kartları (dosya sayısıyla), dosya listesi, klasöre göre filtre, adla arama
- **Klasörler:** ekle / düzenle / sil (aynı adlı klasör eklenemez, içinde dosya olan klasör silinemez)
- **Yükleme:** yalnız izinli türler, en fazla 10 MB, kişi başı 100 MB kota; menünün altında doluluk göstergesi (%80 sarı, %95 kırmızı)
- **Çöp kutusu:** çöpe at, geri yükle, kalıcı sil (çöpteki dosyalar kotadan yer kaplar)
- **Yıldızlı** ve **Son Dosyalar** (son yüklenen 10 dosya)
- **Paylaşım:** tek tıkla paylaşım linki (Kopyala düğmesiyle), kullanıcı adı ya da e-posta ile kişiye paylaşım, paylaşımı kaldırma; **Benimle Paylaşılanlar**
- **Profil:** ad, kullanıcı adı, e-posta, fotoğraf; mevcut parola sorularak parola değiştirme

<table>
  <tr>
    <td width="50%"><a href="docs/img/dosyalarim.png"><img src="docs/img/dosyalarim.png" alt="Dosyalarım"></a><br><sub>Dosyalarım: klasör kartları, arama, yıldız ve kota göstergesi</sub></td>
    <td width="50%"><a href="docs/img/dosya-yukle.png"><img src="docs/img/dosya-yukle.png" alt="Dosya yükle"></a><br><sub>Dosya yükleme: tür, boyut ve kota kontrolü</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/paylasim-linki.png"><img src="docs/img/paylasim-linki.png" alt="Paylaşım linki"></a><br><sub>Paylaşılan dosya: rozet, link kutusu ve Kopyala düğmesi</sub></td>
    <td width="50%"><a href="docs/img/kisiye-paylas.png"><img src="docs/img/kisiye-paylas.png" alt="Kişiye paylaş"></a><br><sub>Kullanıcı adı ya da e-posta ile kişiye paylaşım ve mevcut paylaşımlar</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/benimle-paylasilanlar.png"><img src="docs/img/benimle-paylasilanlar.png" alt="Benimle Paylaşılanlar"></a><br><sub>Başkalarının paylaştığı dosyalar (sahibinin adıyla)</sub></td>
    <td width="50%"><a href="docs/img/yildizli.png"><img src="docs/img/yildizli.png" alt="Yıldızlı"></a><br><sub>Yıldızlı dosyalar</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/cop-kutusu.png"><img src="docs/img/cop-kutusu.png" alt="Çöp Kutusu"></a><br><sub>Çöp kutusu: geri yükle ya da kalıcı sil</sub></td>
    <td width="50%"><a href="docs/img/profil.png"><img src="docs/img/profil.png" alt="Profil"></a><br><sub>Profil bilgileri ve parola değiştirme</sub></td>
  </tr>
</table>

### Yönetici paneli

- **Dashboard:** üye, klasör, dosya sayısı ve kullanılan alan; **SignalR ile canlı güncellenir** (dosya yüklenince, çöpe atılınca, silinince, klasör eklenip silinince, üye kaydolunca); son yüklenen 5 dosya
- **Klasör ve dosya yönetimi:** bütün üyelerin kayıtları, sahibi sütunuyla
- **Dosya türleri (AJAX):** izinli uzantılar sayfa yenilenmeden eklenir, düzenlenir, silinir
- **Üye yönetimi:** ekle, güncelle, aktif/pasif, sil (yönetici üye ve dosyası olan üye silinemez)
- **Yetki yönetimi:** yetki ekle/sil, üyeye yetki ver/kaldır

<table>
  <tr>
    <td width="50%"><a href="docs/img/admin-dashboard.png"><img src="docs/img/admin-dashboard.png" alt="Yönetim paneli"></a><br><sub>Dashboard: sayaç kartları ve son yüklenen dosyalar</sub></td>
    <td width="50%"><a href="docs/img/signalr.png"><img src="docs/img/signalr.png" alt="SignalR"></a><br><sub>Başka bir oturumdan dosya yüklenince kartlar ve mesaj kutusu sayfa yenilenmeden güncellenir</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/klasorler.png"><img src="docs/img/klasorler.png" alt="Klasörler"></a><br><sub>Klasörler (sahibi ve dosya sayısıyla)</sub></td>
    <td width="50%"><a href="docs/img/dosyalar.png"><img src="docs/img/dosyalar.png" alt="Dosyalar"></a><br><sub>Bütün üyelerin dosyaları</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/dosya-turleri.png"><img src="docs/img/dosya-turleri.png" alt="Dosya türleri"></a><br><sub>Dosya türleri: AJAX ile ekle / düzenle / sil</sub></td>
    <td width="50%"><a href="docs/img/uyeler.png"><img src="docs/img/uyeler.png" alt="Üyeler"></a><br><sub>Üyeler: yetkiler ve aktif/pasif durumu</sub></td>
  </tr>
  <tr>
    <td width="50%"><a href="docs/img/uye-yetkileri.png"><img src="docs/img/uye-yetkileri.png" alt="Üye yetkileri"></a><br><sub>Bir üyenin yetkileri: ver / kaldır</sub></td>
    <td width="50%"><a href="docs/img/yetkiler.png"><img src="docs/img/yetkiler.png" alt="Yetkiler"></a><br><sub>Yetkiler (roller) ve üye sayıları</sub></td>
  </tr>
</table>

## Mimari

**MVC istek akışı:** her istek bir controller action'ına gelir; veri repository üzerinden Entity Framework Core ile okunur/yazılır, AutoMapper ile ViewModel'e çevrilip Razor view'a verilir. Kullanıcı ve yetki işlemleri Identity'nin `UserManager` / `RoleManager` sınıflarıyla yapılır.

```mermaid
flowchart LR
    T["Tarayıcı"] -->|"1 - HTTP isteği"| C["Controller"]
    C -->|"2"| R["Repository<br/>GenericRepository"]
    R -->|"3"| D["AppDbContext<br/>EF Core"]
    D -->|"4 - SQL"| S[("SQL Server")]
    S -->|"5 - kayıtlar"| D
    D --> R
    R -->|"6 - varlık"| C
    C -->|"7 - AutoMapper"| VM["ViewModel"]
    VM -->|"8"| V["Razor View<br/>SB Admin 2"]
    V -->|"9 - HTML"| T
    C -.->|"üye ve yetki"| ID["Identity<br/>UserManager / SignInManager"]
    ID -.-> D
```

**SignalR akışı:** yönetim paneli açıldığında `/general-hub`'a WebSocket ile bağlanır. Bir işlem başarılı olunca controller `GeneralHub.SendStats` ile güncel sayıları bağlı yöneticilere gönderir.

```mermaid
sequenceDiagram
    participant A as Yönetici dashboard
    participant H as GeneralHub
    participant U as Üye tarayıcısı
    participant P as PanelController
    A->>H: Bağlan (/general-hub, WebSocket)
    U->>P: POST /Panel/Upload
    P->>P: Dosyayı diske ve veritabanına kaydet
    P->>H: SendStats (sayılar + mesaj)
    H-->>A: Clients.All.SendAsync onStatsChange
    A->>A: 4 kart ve mesaj kutusu güncellenir
    P-->>U: Dosyalarım sayfasına yönlendir
```

## Veritabanı

Identity tabloları (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims` …) ve uygulama tabloları: `Folders`, `FileItems`, `SharedFiles`, `FileTypes`. Uygulama tablolarının ortak alanları: `Id`, `IsActive`, `Created`, `Updated`.

```mermaid
erDiagram
    AspNetUsers ||--o{ Folders : "Folders.UserId (Cascade)"
    AspNetUsers ||--o{ FileItems : "FileItems.UserId (RESTRICT)"
    Folders ||--o{ FileItems : "FileItems.FolderId (Cascade)"
    AspNetUsers ||--o{ SharedFiles : "SharedFiles.UserId (RESTRICT)"
    FileItems ||--o{ SharedFiles : "SharedFiles.FileItemId (Cascade)"

    AspNetUsers {
        string Id PK
        string UserName
        string Email
        string FullName
        string PhotoUrl
    }
    Folders {
        int Id PK
        string Name
        string UserId FK
    }
    FileItems {
        int Id PK
        string Name
        string Extension
        string FileUrl
        long Size
        bool IsDeleted
        bool IsStarred
        string ShareToken
        int FolderId FK
        string UserId FK
    }
    SharedFiles {
        int Id PK
        int FileItemId FK
        string UserId FK
    }
    FileTypes {
        int Id PK
        string Name
        string Extension
    }
```

Kullanıcıdan dosyaya iki silme yolu olduğu için `FileItems.UserId` ve `SharedFiles.UserId` Restrict. (Kullanıcı → Klasör → Dosya ve Kullanıcı → Dosya; SQL Server aynı tabloya iki cascade yolunu kabul etmez.) Bu yüzden dosyası olan üye silinemez; klasör silinince dosyaları, dosya kalıcı silinince paylaşımları cascade ile silinir. `FileTypes` bağımsız bir tablodur: yüklemede dosyanın uzantısı bu listede ve aktif mi diye bakılır.

Migration sonrası hazır gelen veriler:
- 2 yetki (`Admin`, `Uye`), 2 üye (yönetici ve üye)
- 4 klasör, 4 örnek dosya (PDF, TXT, PNG), 1 paylaşım (yöneticiden üyeye)
- 9 dosya türü (`.exe` yüklemeye kapalı)

## Proje yapısı

```
DosyaPortali/
├── Controllers/     Home, Panel (üye arayüzü), Admin, Folder, FileItem, FileType, User, Role
├── Hubs/            GeneralHub (SignalR)
├── Localisation/    ErrorDescription (Identity hata mesajları Türkçe)
├── Models/          AppUser, AppRole, Folder, FileItem, SharedFile, FileType, AppDbContext, SeedData
├── ViewModels/      Ekranlarda kullanılan modeller (XModel)
├── Repositories/    GenericRepository<T> ve her varlık için repository
├── Mapping/         AutoMapper profili
├── Migrations/      Veritabanı migration'ı (m1)
├── Views/           Razor sayfaları (_LayoutAdmin yönetim, _LayoutUser üye arayüzü)
└── wwwroot/
    ├── sbadmin/     SB Admin 2 teması
    ├── js/          signalr.js
    ├── uploads/     Yüklenen dosyalar (4 örnek dosya ile gelir)
    └── userPhotos/  Üye fotoğrafları
docs/img/            README ekran görüntüleri
```

## Kurulum

Gereksinimler: Visual Studio 2022, .NET 7 SDK, SQL Server (ya da Visual Studio ile gelen LocalDB).

1. Projeyi GitHub'dan indirin (Code → Download ZIP) ve klasöre çıkarın, ya da `git clone` ile klonlayın.
2. `DosyaPortali.sln` dosyasını Visual Studio 2022 ile açın. Paketler (NuGet) otomatik geri yüklenir.
3. Bağlantı cümlesi `DosyaPortali/appsettings.json` içindeki `sqlCon`'dur. Varsayılan LocalDB'dir:
   ```
   Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DosyaPortalDB;Integrated Security=True;TrustServerCertificate=True
   ```
   SQL Server kullanılacaksa örneğin:
   ```
   Data Source=.;Initial Catalog=DosyaPortalDB;User Id=sa;Password=123;TrustServerCertificate=True
   ```
4. Tools → NuGet Package Manager → Package Manager Console'u açın. Default project olarak `DosyaPortali` seçili olsun ve şu komutu çalıştırın:
   ```
   Update-Database
   ```
   Veritabanı oluşur; tablolar, ilişkiler ve örnek veriler eklenir.
5. Ctrl+F5 (Start Without Debugging) ile çalıştırın.

"Tablo yok" gibi bir hata alırsanız veritabanını sıfırlayıp yeniden kurun:
```
Drop-Database
```
(onay sorusuna `Y`), ardından yine `Update-Database`.

## Demo hesapları

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `Demo.123` |
| Üye | `uye` | `Demo.123` |

Yönetici girişten sonra yönetim paneline, üye "Dosyalarım" sayfasına yönlenir. Yönetici, menüdeki "Kullanıcı Paneline Geç" ile kendi dosyalarına geçer. Üst üste 3 hatalı parola girilen hesap 3 dakika kilitlenir.

## Ayarlar

`DosyaPortali/appsettings.json` → `AppSettings`:
- `MaxFileSizeMB`: tek dosya için en büyük boyut (varsayılan 10)
- `QuotaMB`: üye başına toplam depolama kotası (varsayılan 100)

Notlar:
- Tüm CSS ve JavaScript dosyaları `wwwroot` altındadır, çalışmak için internet gerekmez. Yalnızca yazı tipi (Google Fonts) internet varken daha güzel görünür.
- Yüklenen dosyalar veritabanında değil `wwwroot/uploads` klasöründe Guid adlarıyla tutulur, veritabanında yalnızca dosya bilgileri bulunur.
- Paylaşım linkindeki anahtar rastgele bir Guid'dir; link kaldırılınca ya da dosya çöpe atılınca geçersiz olur.

## Kullanılan paketler

| Paket | Sürüm | Ne için |
|---|---|---|
| Microsoft.EntityFrameworkCore | 7.0.20 | ORM |
| Microsoft.EntityFrameworkCore.SqlServer | 7.0.20 | SQL Server sağlayıcısı |
| Microsoft.EntityFrameworkCore.Tools | 7.0.20 | Package Manager Console komutları (`Add-Migration`, `Update-Database`) |
| Microsoft.EntityFrameworkCore.Design | 7.0.20 | Migration tasarım zamanı desteği |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 7.0.20 | Identity üyelik sistemi |
| Microsoft.AspNetCore.SignalR.Client | 7.0.20 | SignalR istemcisi |
| AutoMapper | 16.2.0 | Model ↔ ViewModel dönüşümü |
| AspNetCoreHero.ToastNotification | 1.1.0 | Bildirimler (Notyf) |
| NETCore.Encrypt | 2.1.1 | Vize sürümünden kalan şifreleme kütüphanesi |

İstemci tarafı (`wwwroot` içinde, CDN yok): SB Admin 2 (Bootstrap 4.6), jQuery, jQuery Validation, Font Awesome, SignalR JavaScript istemcisi (`wwwroot/js/signalr.js`).

## Geliştirici

**Ozan Akay**
Akdeniz Üniversitesi · Bilgisayar Programcılığı
İnternet Programcılığı I dersi projesi (vize + final)
