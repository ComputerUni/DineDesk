using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutNavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
