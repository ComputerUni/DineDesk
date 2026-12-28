using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultTestimonialViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
