using System.ComponentModel.DataAnnotations;

namespace OgrenciSistemi.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta alanı boş bırakılamaz.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre alanı boş bırakılamaz.")]
        public string Password { get; set; }
    }
}

