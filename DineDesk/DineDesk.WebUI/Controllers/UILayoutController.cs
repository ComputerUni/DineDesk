using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
