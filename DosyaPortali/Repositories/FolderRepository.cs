using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class FolderRepository : GenericRepository<Folder>
    {
        public FolderRepository(AppDbContext context) : base(context)
        {
        }
    }
}
