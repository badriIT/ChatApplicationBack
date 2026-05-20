using Ai_saas_StartUp.Enums;

namespace Ai_saas_StartUp.Modules.user.Dtos.Response
{
    public class UsersAllForSearch
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public AccessEnum Role { get; set; }
    }
}
