using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace OgrenciSistemi.Models
{
    public class Message
    {
        public int Id { get; set; }

        public string SenderId { get; set; }
        public string ReceiverId { get; set; }

        [ForeignKey(nameof(SenderId))]
        public ApplicationUser Sender { get; set; }

        [ForeignKey(nameof(ReceiverId))]
        public ApplicationUser Receiver { get; set; }
        public string Content { get; set; }

        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }
    }
}
