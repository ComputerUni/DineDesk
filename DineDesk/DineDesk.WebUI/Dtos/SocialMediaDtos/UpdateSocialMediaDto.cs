using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.SocialMediaDtos
{
    public class UpdateSocialMediaDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Url { get; set; }
        public string? Icon { get; set; }
    }
}
