using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.Controllers
{
    public class SignalRDefaultController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
