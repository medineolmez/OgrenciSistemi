using OgrenciSistemi.Models;

namespace OgrenciSistemi.Models
{
    public class KocOgrenci
    {
        public int Id { get; set; }

        public string KocId { get; set; }
        public ApplicationUser Koc { get; set; }

        public string OgrenciId { get; set; }
        public ApplicationUser Ogrenci { get; set; }
    }
}
