using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.BasketDtos
{
    public class ResultBasketDto : BaseDto
    {
        public decimal Price { get; set; }
        public int Count { get; set; }
        public decimal TotalPrice { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public int MenuTableId { get; set; }
    }
}
