using Microsoft.AspNetCore.Mvc;

namespace Omu.StoreAwesome.WebUI.Controllers
{
    public class AdminEditorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}