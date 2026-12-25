using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.BookingDtos
{
    public class UpdateBookingDto : BaseDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Mail { get; set; }
        public int? Person { get; set; }
        public DateTime? Date { get; set; }
    }
}
