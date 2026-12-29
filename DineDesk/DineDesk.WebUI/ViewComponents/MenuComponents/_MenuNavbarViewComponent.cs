using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.MenuComponents
{
    public class _MenuNavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
