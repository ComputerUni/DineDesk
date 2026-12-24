using DineDesk.DTO.ProductDtos;
using System.Text.Json.Serialization;

namespace DineDesk.DTO.CategoryDtos;

public class CreateCategoryDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
}
