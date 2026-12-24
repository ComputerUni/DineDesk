using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.CategoryDtos
{
    public class UpdateCategoryDto : BaseDto
    {
        public string? Name { get; set; }
        public bool Status { get; set; }
    }
}
