using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultOurMenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
