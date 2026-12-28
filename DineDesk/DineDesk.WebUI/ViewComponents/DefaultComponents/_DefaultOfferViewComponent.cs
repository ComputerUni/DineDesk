using DineDesk.WebUI.Dtos.DiscountDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DineDesk.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultOfferViewComponent(IHttpClientFactory _httpClientFactory) : ViewComponent
    {
       public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync("Discounts");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultDiscountDto>>(jsonData);
                return View(values);
            }
            return View(new List<ResultDiscountDto>());
        }
    }
}
