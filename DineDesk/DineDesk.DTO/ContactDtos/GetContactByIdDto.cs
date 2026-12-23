using DineDesk.DTO.Common;

namespace DineDesk.DTO.ContactDtos;

public class GetContactByIdDto : BaseDto
{
    public string Location { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string FooterDescription { get; set; }
    public string OpenDays { get; set; }
    public string OpenHours { get; set; }
}
