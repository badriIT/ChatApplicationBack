using System.Text.Json.Serialization;
using Ai_saas_StartUp.Enums;

namespace Ai_saas_StartUp.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        public int UserId { get; set; } 
        public string Name { get; set; }
        public string Email { get; set; }
        public AccessEnum Role { get; set; } = AccessEnum.User;        
        public string? ConnectionId { get; set; }

        [JsonIgnore]
        public User user { get; set; }  
     
        

    }
}
