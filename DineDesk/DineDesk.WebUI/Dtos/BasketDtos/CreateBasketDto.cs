namespace DineDesk.WebUI.Dtos.BasketDtos
{
    public class CreateBasketDto
    {
        public int ProductId { get; set; }
        public int MenuTableId { get; set; }
        public decimal Price { get; set; }
    }
}
