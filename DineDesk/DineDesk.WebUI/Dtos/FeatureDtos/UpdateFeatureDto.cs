using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.FeatureDtos
{
    public class UpdateFeatureDto : BaseDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
}
