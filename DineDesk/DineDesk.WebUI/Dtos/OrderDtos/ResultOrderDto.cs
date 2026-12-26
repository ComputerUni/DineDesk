using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.OrderDtos
{
    public class ResultOrderDto : BaseDto
    {
        public string TableNumber { get; set; }
        public string Description { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
    }

}
