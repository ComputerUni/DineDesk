using DineDesk.WebUI.Dtos.BasketDtos;
using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.MenuTableDtos
{
    public class GetMenuTableByIdDto : BaseDto
    {
        public string Name { get; set; }
        public bool Status { get; set; }
        public List<ResultBasketDto> Baskets { get; set; }
    }
}
