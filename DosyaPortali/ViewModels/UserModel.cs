using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    // Identity kullanıcısının Id'si string olduğu için BaseModel'den türemez (08-Identity kalıbı)
    public class UserModel
    {
        public string? Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        [Required(ErrorMessage = "Kullanıcı Adı Giriniz!")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Parola")]
        [Required(ErrorMessage = "Parola Giriniz!")]
        public string Password { get; set; }

        [Display(Name = "Yetki")]
        [Required(ErrorMessage = "Yetki Giriniz!")]
        public string Role { get; set; }

        // Pasif üye = süresiz kilitli (LockoutEnd), ayrı bir tablo alanı yok
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        [Display(Name = "Fotoğraf")]
        public string? PhotoUrl { get; set; }
    }
}
