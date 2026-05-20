using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Ai_saas_StartUp.Models
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        public int SenderUserId { get; set; }   // Who sent the message
        public int ReceiverUserId { get; set; } // Who receives the message

        public int MessageWrapId { get; set; }

        [JsonIgnore]
        public MessageWrap MessageWrap { get; set; }

        [Required]
        public string Text { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("SenderUserId")]
        public UserProfile? Sender { get; set; }

        [ForeignKey("ReceiverUserId")]
        public UserProfile? Receiver { get; set; }
    }
}