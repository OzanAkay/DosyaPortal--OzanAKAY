namespace DosyaPortali.Models
{
    // Bir dosyanın başka bir üyeyle paylaşılması (UserId: paylaşılan kişi)
    public class SharedFile : BaseEntity
    {
        public int FileItemId { get; set; }
        public FileItem FileItem { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
