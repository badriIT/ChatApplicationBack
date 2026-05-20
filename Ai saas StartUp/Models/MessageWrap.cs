using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Models
{
    public class MessageWrap
    {
        [Key]
        public int Id { get; set; }
        public int WhoSentId { get; set; }
        public int WhoGetId { get; set; }
        public string UniversalKey { get; set; } = Guid.NewGuid().ToString("N").Substring(0, 10);
        public List<Message> Messages { get; set; } = new();


        [ForeignKey("WhoSentId")]
        public UserProfile? Sender { get; set; }
        [ForeignKey("WhoGetId")]
        public UserProfile? Receiver { get; set; }
    }
}
