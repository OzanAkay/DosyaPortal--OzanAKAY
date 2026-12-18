using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class FileItemModel : BaseModel
    {
        // Zorunlu değil: Add'de boşsa yüklenen dosyanın adından, Update'te boşsa eski addan alınır
        [Display(Name = "Dosya Adı")]
        public string? Name { get; set; }

        public string? FileUrl { get; set; }

        public string? Extension { get; set; }

        [Display(Name = "Boyut")]
        public long Size { get; set; }

        [Display(Name = "Klasör")]
        public int FolderId { get; set; }

        public string? FolderName { get; set; }

        public string? UserId { get; set; }

        // Liste ekranında dosya sahibinin kullanıcı adı
        [Display(Name = "Sahibi")]
        public string? OwnerName { get; set; }

        [Display(Name = "Yıldızlı")]
        public bool IsStarred { get; set; }

        // Paylaşım linki (boşsa paylaşılmıyor)
        public string? ShareToken { get; set; }

        [Display(Name = "Dosya")]
        public IFormFile? UploadFile { get; set; }
    }
}
