using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutFooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
