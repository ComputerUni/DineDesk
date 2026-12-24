using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
