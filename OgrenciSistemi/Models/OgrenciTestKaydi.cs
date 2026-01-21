using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace OgrenciSistemi.Models
{
    public class OgrenciTestKaydi
    {
        public int Id { get; set; }

        public string? UserId { get; set; }  

        [Required]
        public int DersId { get; set; }
        public Ders? Ders { get; set; }


        [Required]
        public int CozulenSoruSayisi { get; set; }

        [Required]
        public int DogruSayisi { get; set; }

        [Required]
        public int YanlisSayisi { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        public ApplicationUser? User { get; set; }

    }
}

