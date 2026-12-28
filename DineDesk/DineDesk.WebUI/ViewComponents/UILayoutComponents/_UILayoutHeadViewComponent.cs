using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutHeadViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
