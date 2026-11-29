# Dosya Yönetim Portalı

İnternet Programcılığı I dersi vize projesi. Drive, Dropbox ve OneDrive gibi servislerden esinlenen, üyelerin dosyalarını klasörlerde saklayabildiği, yükleyip indirebildiği bir web portalıdır. Yönetici paneli üzerinden üyeler, klasörler, dosyalar ve yüklemeye izin verilen dosya türleri yönetilir.

## Teknolojiler

- ASP.NET Core MVC (.NET 7), Visual Studio 2022
- SQL Server, Entity Framework Core 7 (Code-First, Migration)
- Repository deseni (`GenericRepository<T>`)
- AutoMapper (Model ↔ ViewModel dönüşümü)
- Cookie tabanlı kimlik doğrulama ve rol bazlı yetkilendirme (`Admin`, `Uye`)
- Parolalar MD5 + salt ile saklanır (`NETCore.Encrypt`)
- SB Admin 2 teması (Bootstrap 4.6), jQuery, AJAX
- Bildirimler: AspNetCoreHero.ToastNotification (Notyf)

## Özellikler

**Yönetici paneli**
- Dashboard: üye, klasör ve dosya sayısı, toplam kullanılan alan, son yüklenen 5 dosya
- Klasör yönetimi: ekle, güncelle, sil (aynı adlı klasör eklenemez, içinde dosya olan klasör silinemez)
- Dosya yönetimi: yükle, indir, yeniden adlandır, klasör değiştir, sil
  - Yalnızca izinli dosya türleri yüklenebilir, en fazla 10 MB
- Dosya türleri: izinli uzantıların listesi, sayfa yenilenmeden (AJAX) ekle, düzenle, sil
- Üye yönetimi: ekle, güncelle, sil (yönetici üye silinemez), profil sayfası (bilgi, parola, fotoğraf)

**Genel**
- Üye kaydı (fotoğraflı), giriş, çıkış
- Yetkisiz erişimde "Erişim Engellendi" sayfası

## Proje yapısı

```
DosyaPortali/
├── Controllers/     Admin, Folder, FileItem, FileType, User, Home
├── Models/          Varlıklar (User, Folder, FileType, FileItem), AppDbContext, SeedData
├── ViewModels/      Ekranlarda kullanılan modeller (XModel)
├── Repositories/    GenericRepository<T> ve her varlık için repository
├── Mapping/         AutoMapper profili
├── Migrations/      Veritabanı migration'ları
├── Views/           Razor sayfaları
└── wwwroot/
    ├── sbadmin/     SB Admin 2 teması
    ├── uploads/     Yüklenen dosyalar (3 örnek dosya ile gelir)
    └── userPhotos/  Üye fotoğrafları
```

## Veritabanı

Dört tablo: `Users`, `Folders`, `FileTypes`, `FileItems`. Hepsinde ortak alanlar: `Id`, `IsActive`, `Created`, `Updated`. Bir klasörde birden çok dosya olabilir (`Folder` 1 - N `FileItem`).

Migration sonrası hazır gelen veriler:
- 2 üye (yönetici ve üye), 3 klasör, 9 dosya türü (`.exe` yüklemeye kapalı)
- 3 örnek dosya (PDF, TXT, PNG)

## Kurulum (laboratuvar bilgisayarı)

Gereksinimler: Visual Studio 2022, .NET 7, SQL Server.

1. Projeyi GitHub'dan indirin (Code → Download ZIP) ve klasöre çıkarın, ya da `git clone` ile klonlayın.
2. `DosyaPortali.sln` dosyasını Visual Studio 2022 ile açın. Paketler (NuGet) otomatik geri yüklenir.
3. `DosyaPortali/appsettings.json` içindeki `sqlCon` bağlantı cümlesini bilgisayarınıza göre düzenleyin:
   ```
   Data Source=.;Initial Catalog=DosyaPortal_OzanAkay;User Id=sa;Password=123;TrustServerCertificate=True
   ```
   Eğer `Data Source=.` çalışmazsa LocalDB ile deneyin:
   ```
   Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DosyaPortal_OzanAkay;Integrated Security=True;TrustServerCertificate=True
   ```
4. Tools → NuGet Package Manager → Package Manager Console'u açın. Default project olarak `DosyaPortali` seçili olsun ve şu komutu çalıştırın:
   ```
   Update-Database
   ```
   Veritabanı oluşur, tablolar ve örnek veriler eklenir.
5. Ctrl+F5 (Start Without Debugging) ile çalıştırın.

"Tablo yok" gibi bir hata alırsanız veritabanını sıfırlayıp yeniden kurun:
```
Drop-Database
```
(onay sorusuna `Y`), ardından yine `Update-Database`.

## Demo hesapları

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `123456` |
| Üye | `uye` | `123456` |

Yönetici girişten sonra yönetim paneline, üye ana sayfaya yönlenir. Üye hesabıyla yönetim sayfalarına girilmeye çalışılırsa "Erişim Engellendi" sayfası görünür.

## Notlar

- Tüm CSS ve JavaScript dosyaları `wwwroot` altındadır, çalışmak için internet gerekmez. Yalnızca yazı tipi (Google Fonts) ve bildirim ikonları internet varken daha güzel görünür.
- Yüklenen dosyalar veritabanında değil `wwwroot/uploads` klasöründe tutulur, veritabanında yalnızca dosya bilgileri bulunur.
