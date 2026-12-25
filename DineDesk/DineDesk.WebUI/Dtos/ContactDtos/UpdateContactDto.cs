using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.ContactDtos
{
    public class UpdateContactDto : BaseDto
    {
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? FooterDescription { get; set; }
        public string? OpenDays { get; set; }
        public string? OpenHours { get; set; }
    }
}
