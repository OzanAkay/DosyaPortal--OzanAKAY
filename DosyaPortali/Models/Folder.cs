namespace DosyaPortali.Models
{
    public class Folder : BaseEntity
    {
        public string Name { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
