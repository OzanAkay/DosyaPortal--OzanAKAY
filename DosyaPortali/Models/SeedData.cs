using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            // Roller: sabit Id ve ConcurrencyStamp (her migration'da değişmesin)
            modelBuilder.Entity<AppRole>().HasData(
                new AppRole() { Id = "f57b2767-9209-4ca1-aead-230f756e5cfd", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "66d177c1-f4a0-4665-b917-245ff75316a1" },
                new AppRole() { Id = "91240412-f443-4a09-a51f-56b87156d2c1", Name = "Uye", NormalizedName = "UYE", ConcurrencyStamp = "ca86acb1-c5b7-4eed-b006-177a15e2ce3c" }
            );

            // Parola: Demo.123 (PasswordHasher<AppUser> ile bir kez hesaplandı). SecurityStamp boş olursa giriş hata verir
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser() { Id = "f6996045-0564-4033-be5a-7df4ac87a0ce", FullName = "Yönetici", UserName = "admin", NormalizedUserName = "ADMIN", Email = "admin@dosyaportali.com", NormalizedEmail = "ADMIN@DOSYAPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEIMGhuv22IzEKx+SXc2yIKP/Cvz71yV4p5GbevRiUhuVybQSU6RByoaXgmrkvf9ATw==", SecurityStamp = "1e2ce739-c225-4794-8631-b98f2beaf813", ConcurrencyStamp = "082c21f8-8a35-4178-ab33-ea6d8bbe4b05", LockoutEnabled = true, PhotoUrl = "no-img.png" },
                new AppUser() { Id = "b7601bbe-e6ba-4b37-827e-a3b0897ef6aa", FullName = "Örnek Üye", UserName = "uye", NormalizedUserName = "UYE", Email = "uye@dosyaportali.com", NormalizedEmail = "UYE@DOSYAPORTALI.COM", EmailConfirmed = true, PasswordHash = "AQAAAAIAAYagAAAAEIMGhuv22IzEKx+SXc2yIKP/Cvz71yV4p5GbevRiUhuVybQSU6RByoaXgmrkvf9ATw==", SecurityStamp = "f28df4fb-19f7-498c-baef-a1fb3194083f", ConcurrencyStamp = "f5333c06-c3e3-48f2-9707-0825a1ad4db6", LockoutEnabled = true, PhotoUrl = "no-img.png" }
            );

            // admin -> Admin, uye -> Uye
            modelBuilder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>() { UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", RoleId = "f57b2767-9209-4ca1-aead-230f756e5cfd" },
                new IdentityUserRole<string>() { UserId = "b7601bbe-e6ba-4b37-827e-a3b0897ef6aa", RoleId = "91240412-f443-4a09-a51f-56b87156d2c1" }
            );

            modelBuilder.Entity<Folder>().HasData(
                new Folder() { Id = 1, Name = "Ders Notları", UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Folder() { Id = 2, Name = "Ödevler", UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Folder() { Id = 3, Name = "Belgeler", UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Folder() { Id = 4, Name = "Belgelerim", UserId = "b7601bbe-e6ba-4b37-827e-a3b0897ef6aa", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
            );

            // IsActive = yüklemeye izinli mi (.exe pasif: reddetme demosu için)
            modelBuilder.Entity<FileType>().HasData(
                new FileType() { Id = 1, Name = "PDF Belgesi", Extension = ".pdf", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 2, Name = "Word Belgesi", Extension = ".docx", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 3, Name = "Excel Tablosu", Extension = ".xlsx", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 4, Name = "PowerPoint Sunusu", Extension = ".pptx", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 5, Name = "Metin Dosyası", Extension = ".txt", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 6, Name = "JPEG Resmi", Extension = ".jpg", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 7, Name = "PNG Resmi", Extension = ".png", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 8, Name = "ZIP Arşivi", Extension = ".zip", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileType() { Id = 9, Name = "Çalıştırılabilir Dosya", Extension = ".exe", IsActive = false, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
            );

            // Örnek dosyalar: wwwroot/uploads içinde FileUrl adlı dosyalar vardır, Size gerçek bayt sayısıdır
            modelBuilder.Entity<FileItem>().HasData(
                new FileItem() { Id = 1, Name = "ASP.NET Core MVC Notları", FileUrl = "3447f431-0750-4050-9206-8103b7f7e761.pdf", Extension = ".pdf", Size = 52136, FolderId = 1, UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileItem() { Id = 2, Name = "Vize Proje Plani", FileUrl = "8f52a7c5-e465-4d31-be24-a5326610b304.txt", Extension = ".txt", Size = 684, FolderId = 2, UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new FileItem() { Id = 3, Name = "Portal Logosu", FileUrl = "70f3bac3-8662-4e0a-9a60-f182178d95f6.png", Extension = ".png", Size = 1095, FolderId = 3, UserId = "f6996045-0564-4033-be5a-7df4ac87a0ce", IsActive = true, Created = new DateTime(2026, 11, 3), Updated = new DateTime(2026, 11, 3) },
                new FileItem() { Id = 4, Name = "Portal Logosu", FileUrl = "dbf5fa90-a10c-4a87-8a20-1a9264a9af09.png", Extension = ".png", Size = 1095, FolderId = 4, UserId = "b7601bbe-e6ba-4b37-827e-a3b0897ef6aa", IsActive = true, Created = new DateTime(2026, 11, 4), Updated = new DateTime(2026, 11, 4) }
            );

            // admin'in "ASP.NET Core MVC Notları" dosyası uye ile paylaşılmış
            modelBuilder.Entity<SharedFile>().HasData(
                new SharedFile() { Id = 1, FileItemId = 1, UserId = "b7601bbe-e6ba-4b37-827e-a3b0897ef6aa", IsActive = true, Created = new DateTime(2026, 11, 5), Updated = new DateTime(2026, 11, 5) }
            );
        }
    }
}
