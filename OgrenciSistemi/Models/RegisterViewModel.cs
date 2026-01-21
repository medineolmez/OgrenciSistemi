using System.ComponentModel.DataAnnotations;

namespace OgrenciSistemi.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "E-posta")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Şifre")]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Şifre Tekrar")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Rol Seçimi")]
        public string SelectedRole { get; set; }

        [Required]
        public string Ad { get; set; }

        [Required]
        public string Soyad { get; set; }

    }
}
