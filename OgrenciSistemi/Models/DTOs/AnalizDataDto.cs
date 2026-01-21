using System.Collections.Generic;

namespace OgrenciSistemi.Models.DTOs
{
    public class AnalizDataDto
    {
        public List<CalismaSureDto> CalismaSureleri { get; set; }
        public List<CalismaPlanDto> CalismaPlanlari { get; set; }
        public List<TestKayitDto> TestKayitlari { get; set; }
        public List<DersDto> Dersler { get; set; }
    }
}
