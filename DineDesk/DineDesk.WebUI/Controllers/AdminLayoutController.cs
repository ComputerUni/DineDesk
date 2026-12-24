using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
