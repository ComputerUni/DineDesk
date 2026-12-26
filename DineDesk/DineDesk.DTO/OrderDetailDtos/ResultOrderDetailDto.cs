using DineDesk.DTO.Common;

namespace DineDesk.DTO.OrderDetailDtos;

public class ResultOrderDetailDto : BaseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int Count { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int OrderId { get; set; }
}
