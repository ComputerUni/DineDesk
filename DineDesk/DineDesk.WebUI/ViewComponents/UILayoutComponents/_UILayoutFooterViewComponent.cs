using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutFooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
