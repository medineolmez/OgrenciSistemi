using System;
using System.ComponentModel.DataAnnotations;

namespace OgrenciSistemi.Models
{
    public class OgrenciAnaliz
    {
        public int Id { get; set; }

        [Required]
        public string OgrenciId { get; set; }

        [Required]
        public string AnalizMetni { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}
