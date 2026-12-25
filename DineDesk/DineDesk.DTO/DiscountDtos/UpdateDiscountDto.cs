using DineDesk.DTO.Common;

namespace DineDesk.DTO.DiscountDtos;

public class UpdateDiscountDto : BaseDto
{
    public string? Title { get; set; }
    public string? Amount { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
