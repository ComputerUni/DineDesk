using DineDesk.WebUI.Dtos.Common;

namespace DineDesk.WebUI.Dtos.DiscountDtos
{
    public class ResultDiscountDto : BaseDto
    {
        public string Title { get; set; }
        public string Amount { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}
