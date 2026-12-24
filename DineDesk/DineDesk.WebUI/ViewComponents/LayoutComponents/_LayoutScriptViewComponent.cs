using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutScriptViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
