using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class FolderModel : BaseModel
    {
        [Display(Name = "Klasör Adı")]
        [Required(ErrorMessage = "Klasör Adı Giriniz!")]
        public string Name { get; set; }

        public string? UserId { get; set; }

        // Liste ekranında klasör sahibinin kullanıcı adı
        [Display(Name = "Sahibi")]
        public string? OwnerName { get; set; }

        // Liste ekranında klasördeki dosya sayısı
        [Display(Name = "Dosya Sayısı")]
        public int FileCount { get; set; }
    }
}
