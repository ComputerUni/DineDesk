using DineDesk.DTO.BasketDtos;
using DineDesk.DTO.Common;

namespace DineDesk.DTO.MenuTableDtos;

public class GetMenuTableByIdDto : BaseDto
{
    public string Name { get; set; }
    public bool Status { get; set; }
    public List<ResultBasketDto> Baskets { get; set; }
}
