namespace OgrenciSistemi.Models
{
    public class PendingUser
    {
        public int Id { get; set; }

        public string Ad { get; set; }
        public string Soyad { get; set; }

        public string Email { get; set; }
        public string Sifre { get; set; }

        public string Role { get; set; }

        public DateTime BasvuruTarihi { get; set; } = DateTime.Now;
    }
}
