namespace OgrenciSistemi.Models
{
    public class KullaniciListeViewModel
    {
        public string Id { get; set; }          // Kullanıcının Id'si
        public string Email { get; set; }       // E-posta
        public List<string> Roles { get; set; } = new();  // Roller listesi
    }
}
