using DineDesk.DTO.Common;
using DineDesk.DTO.ProductDtos;

namespace DineDesk.DTO.CategoryDtos
{
    public class ResultCategoryDto : BaseDto
    {
        public string Name { get; set; }
        public bool Status { get; set; }
        public IList<ResultProductDto> Products { get; set; }
    }
}
