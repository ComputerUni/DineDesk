using DineDesk.DTO.ProductDtos;

namespace DineDesk.DTO.CategoryDtos;

public class CreateCategoryDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
    public IList<ResultProductDto> Products { get; set; }
}
