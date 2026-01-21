namespace OgrenciSistemi.Models.DTOs
{
    public class TestKayitDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int DersId { get; set; }
        public int CozulenSoruSayisi { get; set; }
        public int DogruSayisi { get; set; }
        public int YanlisSayisi { get; set; }
        public DateTime Tarih { get; set; }
    }
}
