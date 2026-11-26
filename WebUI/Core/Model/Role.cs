namespace Omu.StoreAwesome.WebUI.Core.Model
{
    public class Role : Entity
    {
        public string Name { get; set; }

        public List<UserRole> UserRoles { get; set; }
    }
}