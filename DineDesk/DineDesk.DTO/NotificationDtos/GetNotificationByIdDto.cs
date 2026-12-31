using DineDesk.DTO.Common;

namespace DineDesk.DTO.NotificationDtos;

public class GetNotificationByIdDto : BaseDto
{
    public string Type { get; set; }
    public string Icon { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public bool Status { get; set; }
}
