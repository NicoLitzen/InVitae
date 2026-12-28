using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace INVITAE.Data.Entities
{
    public class Message
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string SenderName { get; set; } = "";
        [Required]
        [StringLength(1000)]
        public string Text { get; set; } = "";
        public DateTimeOffset SentAt { get; set; }
        public bool IsRead { get; set; }
        public string ReceiverId { get; set; } = "";
        [ForeignKey(nameof(ReceiverId))]
        public virtual ApplicationUser? Receiver { get; set; }
    }
}