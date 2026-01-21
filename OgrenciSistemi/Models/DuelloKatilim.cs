using System;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Models
{
    public class DuelloKatilim
    {
        public int Id { get; set; }

        
        public int DuelloId { get; set; }
        public Duello Duello { get; set; }

        
        public string OgrenciId { get; set; }
        public ApplicationUser Ogrenci { get; set; }

        
        public DateTime? GirisZamani { get; set; }
        public DateTime? CikisZamani { get; set; }

        public int ToplamSureDakika { get; set; }

        
        public int DogruSayisi { get; set; }
        public int YanlisSayisi { get; set; }

        public bool KatildiMi { get; set; }
    }
}
