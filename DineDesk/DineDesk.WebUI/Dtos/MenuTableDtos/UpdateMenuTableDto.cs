using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.MenuTableDtos
{
    public class UpdateMenuTableDto : BaseDto
    {
        public string Name { get; set; }
        public bool Status { get; set; }
    }
}
