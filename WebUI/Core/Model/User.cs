using System.ComponentModel.DataAnnotations.Schema;

namespace Omu.StoreAwesome.WebUI.Core.Model
{
    public class User : Entity
    {
        public string Login { get; set; }

        public string Password { get; set; }

        [NotMapped]
        public List<UserRole> UserRoles { get; set; }
    }
}