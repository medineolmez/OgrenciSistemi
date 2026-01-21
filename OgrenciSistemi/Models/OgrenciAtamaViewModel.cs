namespace OgrenciSistemi.Models
{
    public class OgrenciAtamaViewModel
    {
        public string OgrenciId { get; set; }
        public string OgrenciEmail { get; set; }

        public string OgretmenEmail { get; set; }
        public string KocEmail { get; set; }

        
        public string? SeciliOgretmenId { get; set; }
        public string? SeciliKocId { get; set; }
    }
}
