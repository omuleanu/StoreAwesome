using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;

namespace Omu.StoreAwesome.WebUI.Utils.Attributes
{
    public class AdminAttribute : AuthorizeAttribute
    {
        public AdminAttribute()
        {
            Roles = "admin";
        }
    }
}