using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutScriptViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
