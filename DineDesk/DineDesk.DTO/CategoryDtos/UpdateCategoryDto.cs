using DineDesk.DTO.Common;

namespace DineDesk.DTO.CategoryDtos;

public class UpdateCategoryDto : BaseDto
{
    public string? Name { get; set; }
    public bool Status { get; set; }
}
