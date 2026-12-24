using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
