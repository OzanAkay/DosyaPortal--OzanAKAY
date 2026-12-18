using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    public class PasswordModel
    {
        [Display(Name = "Mevcut Parola")]
        [Required(ErrorMessage = "Mevcut Parola Giriniz!")]
        public string CurrentPassword { get; set; }

        [Display(Name = "Yeni Parola")]
        [Required(ErrorMessage = "Yeni Parola Giriniz!")]
        public string Password { get; set; }

        [Display(Name = "Yeni Parola Tekrar")]
        [Required(ErrorMessage = "Yeni Parola Tekrar Giriniz!")]
        public string PasswordConfirm { get; set; }
    }
}
