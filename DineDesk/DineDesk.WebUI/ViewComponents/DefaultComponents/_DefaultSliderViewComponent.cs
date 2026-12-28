using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultSliderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
