using DineDesk.DTO.Common;

namespace DineDesk.DTO.SocialMediaDtos;

public class GetSocialMediaByIdDto : BaseDto
{
    public string Title { get; set; }
    public string Url { get; set; }
    public string Icon { get; set; }
}
