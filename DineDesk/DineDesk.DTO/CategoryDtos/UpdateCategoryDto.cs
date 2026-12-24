using DineDesk.DTO.Common;
using DineDesk.DTO.ProductDtos;
using System.Text.Json.Serialization;

namespace DineDesk.DTO.CategoryDtos;

public class UpdateCategoryDto : BaseDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
}
