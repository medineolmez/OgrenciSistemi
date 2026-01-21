namespace OgrenciSistemi.Models
{
    public class TestSiralamaViewModel
    {
        public string OgrenciEmail { get; set; }
        public int CozulenTest { get; set; }
        public int ToplamDogru { get; set; }
        public int ToplamYanlis { get; set; }
        public int ToplamSoru { get; set; }
        public double BasariYuzdesi { get; set; }

        public List<string> DersAdlari { get; set; } = new();
    }
}

