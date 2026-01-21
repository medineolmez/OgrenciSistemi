namespace OgrenciSistemi.Models.DTOs
{
    public class CalismaSureDto
    {
        public int Id { get; set; }
        public string KullaniciId { get; set; }
        public int DersId { get; set; }
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        public int Dakika { get; set; }
    }
}
