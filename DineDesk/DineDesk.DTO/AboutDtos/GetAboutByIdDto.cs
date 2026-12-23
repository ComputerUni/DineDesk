using DineDesk.DTO.Common;

namespace DineDesk.DTO.AboutDtos;

public class GetAboutByIdDto : BaseDto
{
    public string ImageUrl { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
}
