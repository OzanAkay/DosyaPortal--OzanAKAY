using DosyaPortali.Models;

namespace DosyaPortali.Repositories
{
    public class SharedFileRepository : GenericRepository<SharedFile>
    {
        public SharedFileRepository(AppDbContext context) : base(context)
        {
        }
    }
}
