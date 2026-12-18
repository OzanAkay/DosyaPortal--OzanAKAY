# Dosya Yönetim Portalı

İnternet Programcılığı I dersi projesi (vize + final). Drive, Dropbox ve OneDrive gibi servislerden esinlenen bir dosya portalıdır. Üyeler dosyalarını kendi klasörlerinde saklar, yükler, indirir, yıldızlar, çöp kutusuna atar ve başkalarıyla paylaşır (herkese açık link ya da kişiye). Yönetici paneli üyeleri, yetkileri, klasörleri, dosyaları ve izin verilen dosya türlerini yönetir; paneldeki sayılar SignalR ile sayfa yenilenmeden güncellenir.

## Teknolojiler

- ASP.NET Core MVC (.NET 7), Visual Studio 2022
- SQL Server, Entity Framework Core 7 (Code-First, Migration)
- ASP.NET Core Identity: üyelik, çerez (cookie) tabanlı oturum, rol bazlı yetkilendirme (`Admin`, `Uye`), hatalı girişte hesap kilitleme, Türkçe hata mesajları
- SignalR: yönetici panelinde canlı istatistikler
- Repository deseni (`GenericRepository<T>`), AutoMapper (Model ↔ ViewModel)
- SB Admin 2 teması (Bootstrap 4.6), jQuery, AJAX
- Bildirimler: AspNetCoreHero.ToastNotification (Notyf)

## Özellikler

**Herkese açık**
- Tanıtım sayfası, üye kaydı (fotoğraflı), giriş, çıkış
- Paylaşım linki sayfası (`/Home/Share/{token}`): giriş yapmadan dosya bilgisi ve indirme
- Yetkisiz erişimde "Erişim Engellendi" sayfası

**Üye arayüzü** (Admin ve Uye, herkes yalnız kendi dosyalarını görür)
- Dosyalarım: klasör kartları (dosya sayısıyla), dosya listesi, klasöre göre filtre, adla arama
- Klasör ekle / düzenle / sil (aynı adlı klasör eklenemez, içinde dosya olan klasör silinemez)
- Dosya yükle: yalnız izinli türler, en fazla 10 MB, kişi başı **100 MB kota** (menünün altında doluluk göstergesi, %80 sarı, %95 kırmızı)
- Yeniden adlandır, klasör değiştir, indir
- Çöp kutusu: çöpe at, geri yükle, kalıcı sil (çöpteki dosyalar kotadan yer kaplar)
- Yıldızlı dosyalar, Son Dosyalar (son yüklenen 10 dosya)
- Paylaşım: tek tıkla paylaşım linki oluştur / kaldır (Kopyala düğmesi), kullanıcı adı ya da e-posta ile kişiye paylaş, mevcut paylaşımları kaldır
- Benimle Paylaşılanlar: başkalarının paylaştığı dosyalar (sahibinin adıyla, sadece indirme)
- Profil (ad, kullanıcı adı, e-posta, fotoğraf) ve mevcut parola sorularak parola değiştirme
- Her işlemde sahiplik kontrolü: başkasının dosyasına Id ile erişilemez

**Yönetici paneli** (`Admin`)
- Dashboard: üye, klasör, dosya sayısı ve toplam kullanılan alan; dosya yüklenince, silinince, üye kaydolunca **SignalR ile canlı güncellenir**; son yüklenen 5 dosya
- Klasör ve dosya yönetimi (bütün üyelerin, sahibi sütunuyla)
- Dosya türleri: izinli uzantılar, sayfa yenilenmeden (AJAX) ekle, düzenle, sil
- Üye yönetimi: ekle, güncelle, aktif/pasif, sil (yönetici üye ve dosyası olan üye silinemez)
- Yetki (rol) yönetimi: yetki ekle/sil, üyeye yetki ver/kaldır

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
   Veritabanı oluşur, tablolar, ilişkiler ve örnek veriler eklenir.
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

## Notlar

- Tüm CSS ve JavaScript dosyaları `wwwroot` altındadır, çalışmak için internet gerekmez. Yalnızca yazı tipi (Google Fonts) internet varken daha güzel görünür.
- Yüklenen dosyalar veritabanında değil `wwwroot/uploads` klasöründe Guid adlarıyla tutulur, veritabanında yalnızca dosya bilgileri bulunur.
- Paylaşım linkindeki anahtar rastgele bir Guid'dir; link kaldırılınca ya da dosya çöpe atılınca geçersiz olur.
