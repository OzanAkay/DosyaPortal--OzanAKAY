namespace DosyaPortali.Models
{
    public class FileItem : BaseEntity
    {
        public string Name { get; set; }
        public string FileUrl { get; set; }
        public string Extension { get; set; }
        public long Size { get; set; }
        public int FolderId { get; set; }
        public Folder Folder { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsStarred { get; set; }
        public string? ShareToken { get; set; }
    }
}
