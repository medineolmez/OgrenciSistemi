namespace OgrenciSistemi.Models
{
    public class OgrenciTestOzetViewModel
    {
        public string OgrenciId { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }

        public int CozulenTestSayisi { get; set; }
        public int ToplamDogru { get; set; }
        public int ToplamYanlis { get; set; }
        public int ToplamSoru { get; set; }
        public double BasariYuzdesi { get; set; }
        public List<string> Dersler { get; set; } = new List<string>();
    }
}
