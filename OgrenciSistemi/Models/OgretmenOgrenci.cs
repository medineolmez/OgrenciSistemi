using OgrenciSistemi.Models;

namespace OgrenciSistemi.Models
{
    public class OgretmenOgrenci
    {
        public int Id { get; set; }

        public string OgretmenId { get; set; }
        public ApplicationUser Ogretmen { get; set; }

        public string OgrenciId { get; set; }
        public ApplicationUser Ogrenci { get; set; }
    }
}
