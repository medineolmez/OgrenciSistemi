using Microsoft.AspNetCore.Identity;

namespace OgrenciSistemi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? CoachId { get; set; }  // Hangi koça bağlı?

        public ApplicationUser? Coach { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Role { get; set; }

    }
}
