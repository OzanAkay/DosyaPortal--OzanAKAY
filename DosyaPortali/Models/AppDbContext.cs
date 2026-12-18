using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {

        public DbSet<Folder> Folders { get; set; }
        public DbSet<FileType> FileTypes { get; set; }
        public DbSet<FileItem> FileItems { get; set; }
        public DbSet<SharedFile> SharedFiles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Önce Identity tabloları (AspNetUsers, AspNetRoles ...)
            base.OnModelCreating(modelBuilder);
            modelBuilder.Seed();

            // Kullanıcıdan dosyaya iki silme yolu var (doğrudan ve klasör üzerinden): SQL Server "multiple cascade paths" hatası vermesin
            modelBuilder.Entity<FileItem>().HasOne(f => f.User).WithMany().HasForeignKey(f => f.UserId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SharedFile>().HasOne(s => s.User).WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Restrict);
        }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
