using DineDesk.DTO.Common;

namespace DineDesk.DTO.TestimonialDtos;

public class UpdateTestimonialDto : BaseDto
{
    public string? Name { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string? ImageUrl { get; set; }
    public bool? Status { get; set; }
}
