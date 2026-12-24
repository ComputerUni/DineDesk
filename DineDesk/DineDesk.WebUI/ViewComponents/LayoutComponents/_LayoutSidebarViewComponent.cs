using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
