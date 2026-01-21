using System;
using OgrenciSistemi.Models;

namespace OgrenciSistemi.Models
{
    public class Duello
    {
        public int Id { get; set; }

        
        public string KocId { get; set; }
        public ApplicationUser Koc { get; set; }

        
        public int DersId { get; set; }
        public Ders Ders { get; set; }

        
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }

        public DateTime OlusturmaTarihi { get; set; }
        public bool AktifMi { get; set; }
    }
}
