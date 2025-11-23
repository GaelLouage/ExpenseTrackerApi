using Infra.Enums;
using System.Security.Principal;

namespace Infra.Models
{
    public class UserEntity
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } = Roles.User;
        public List<CategoryEntity> Categories { get; set; } = new();
    }
}
