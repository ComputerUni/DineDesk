using DineDesk.WebUI.Dtos.BookingDtos;
using Microsoft.AspNetCore.Mvc;

namespace DineDesk.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultBookATableViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(new CreateBookingDto());
        }
    }
}
