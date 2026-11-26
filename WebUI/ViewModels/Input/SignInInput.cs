using System.ComponentModel.DataAnnotations;

namespace Omu.StoreAwesome.WebUI.ViewModels.Input
{
    public class SignInInput
    {
        [Required]
        public string Login { get; set; }

        [Required]
        [UIHint("Password")]
        public string Password { get; set; }

        public bool Remember { get; set; }
        
        public string ReturnUrl { get; set; }
    }
}