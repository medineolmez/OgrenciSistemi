namespace OgrenciSistemi.Models
{
    public class CalismaPlani
    {
        public int Id { get; set; }
        public string KullaniciId { get; set; }
        public int DersId { get; set; }
        public string Gun { get; set; }
        public TimeSpan BaslamaSaati { get; set; }
        public TimeSpan BitisSaati { get; set; }
    }
}
