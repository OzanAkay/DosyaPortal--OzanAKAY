using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class FileItemRepository : GenericRepository<FileItem>
    {
        public FileItemRepository(AppDbContext context) : base(context)
        {
        }
    }
}
