using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class SharedFileModel : BaseModel
    {
        public int FileItemId { get; set; }

        public string? UserId { get; set; }

        // Formda: paylaşılacak kişinin kullanıcı adı veya e-postası; listede: kullanıcı adı
        [Display(Name = "Kullanıcı Adı veya E-Posta")]
        [Required(ErrorMessage = "Kullanıcı Adı veya E-Posta Giriniz!")]
        public string UserName { get; set; }

        // Liste ekranları için (paylaşılan kişi, dosya ve sahibi bilgileri)
        [Display(Name = "Adı Soyadı")]
        public string? FullName { get; set; }

        [Display(Name = "Dosya")]
        public string? FileName { get; set; }

        public string? Extension { get; set; }

        public string? FileUrl { get; set; }

        [Display(Name = "Boyut")]
        public long Size { get; set; }

        [Display(Name = "Sahibi")]
        public string? OwnerName { get; set; }
    }
}
