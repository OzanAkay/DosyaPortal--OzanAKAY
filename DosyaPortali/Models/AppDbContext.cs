using Microsoft.EntityFrameworkCore;

namespace DosyaPortali.Models
{
    public class AppDbContext : DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<Folder> Folders { get; set; }
        public DbSet<FileType> FileTypes { get; set; }
        public DbSet<FileItem> FileItems { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Seed();
        }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
