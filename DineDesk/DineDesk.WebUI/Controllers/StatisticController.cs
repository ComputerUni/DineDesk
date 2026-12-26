using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.Controllers
{
    public class StatisticController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
