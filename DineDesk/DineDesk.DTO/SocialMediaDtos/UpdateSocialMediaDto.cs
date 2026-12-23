using DineDesk.DTO.Common;

namespace DineDesk.DTO.SocialMediaDtos
{
    public class UpdateSocialMediaDto : BaseDto
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; }
    }
}
