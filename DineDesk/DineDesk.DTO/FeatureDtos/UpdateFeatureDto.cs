using DineDesk.DTO.Common;

namespace DineDesk.DTO.FeatureDtos;

public class UpdateFeatureDto : BaseDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
