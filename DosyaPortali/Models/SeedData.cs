using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            // Parola: 123456 (MD5 + salt). Salt appsettings'te, değişirse bu hash'ler geçersiz olur
            modelBuilder.Entity<User>().HasData(
                new User() { Id = 1, FullName = "Yönetici", UserName = "admin", Email = "admin@dosyaportali.com", Password = "C2CA72BE3F3EA73E8CEBD7A9A6F547D6", Role = "Admin", PhotoUrl = "no-img.png", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new User() { Id = 2, FullName = "Üye Kullanıcı", UserName = "uye", Email = "uye@dosyaportali.com", Password = "C2CA72BE3F3EA73E8CEBD7A9A6F547D6", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
            );

            modelBuilder.Entity<Folder>().HasData(
                new Folder() { Id = 1, Name = "Ders Notları", UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Folder() { Id = 2, Name = "Ödevler", UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new Folder() { Id = 3, Name = "Belgeler", UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) }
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
                new FileItem() { Id = 1, Name = "ASP.NET Core MVC Notları", FileUrl = "3447f431-0750-4050-9206-8103b7f7e761.pdf", Extension = ".pdf", Size = 52136, FolderId = 1, UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 1), Updated = new DateTime(2026, 11, 1) },
                new FileItem() { Id = 2, Name = "Vize Proje Plani", FileUrl = "8f52a7c5-e465-4d31-be24-a5326610b304.txt", Extension = ".txt", Size = 684, FolderId = 2, UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 2), Updated = new DateTime(2026, 11, 2) },
                new FileItem() { Id = 3, Name = "Portal Logosu", FileUrl = "70f3bac3-8662-4e0a-9a60-f182178d95f6.png", Extension = ".png", Size = 1095, FolderId = 3, UserId = 1, IsActive = true, Created = new DateTime(2026, 11, 3), Updated = new DateTime(2026, 11, 3) }
            );
        }
    }
}
