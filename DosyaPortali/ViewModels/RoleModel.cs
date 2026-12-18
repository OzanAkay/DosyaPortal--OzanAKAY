using System.ComponentModel.DataAnnotations;

namespace DosyaPortali.ViewModels
{
    // Identity rolünün Id'si string olduğu için BaseModel'den türemez
    public class RoleModel
    {
        public string? Id { get; set; }

        [Display(Name = "Yetki Adı")]
        [Required(ErrorMessage = "Yetki Adı Giriniz!")]
        public string Name { get; set; }

        // Liste ekranında bu yetkideki üye sayısı
        [Display(Name = "Üye Sayısı")]
        public int UserCount { get; set; }
    }
}
