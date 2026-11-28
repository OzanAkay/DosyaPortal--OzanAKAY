using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class FileTypeRepository : GenericRepository<FileType>
    {
        public FileTypeRepository(AppDbContext context) : base(context)
        {
        }
    }
}
