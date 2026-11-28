using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class FileTypeModel : BaseModel
    {
        [Display(Name = "Tür Adı")]
        [Required(ErrorMessage = "Tür Adı Giriniz!")]
        public string Name { get; set; }

        [Display(Name = "Uzantı")]
        [Required(ErrorMessage = "Uzantı Giriniz!")]
        public string Extension { get; set; }
    }
}
