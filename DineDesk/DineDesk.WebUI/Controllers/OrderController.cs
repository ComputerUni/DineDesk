using DineDesk.WebUI.Dtos.OrderDetailDtos;
using DineDesk.WebUI.Dtos.OrderDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DineDesk.WebUI.Controllers
{
    public class OrderController(IHttpClientFactory _httpClientFactory) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync("Orders");
            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultOrderDto>>(jsonData);
                return View(values);
            }
            return View(new List<ResultOrderDto>());
        }

        public async Task<IActionResult> Detail(int id)
        {
            ViewBag.OrderId = id;

            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync($"Orders/{id}/details");
            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultOrderDetailDto>>(jsonData);
                return View(values);
            }

            return View(new List<ResultOrderDetailDto>());
        }
    }
}
