using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.NotificationDtos
{
    public class UpdateNotificationDto : BaseDto
    {
        public string Type { get; set; }
        public string Icon { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}
