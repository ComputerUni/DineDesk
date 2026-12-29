using DineDesk.WebUI.Dtos.BasketDtos;
using DineDesk.WebUI.Extensions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DineDesk.WebUI.Controllers
{
    public class BasketController(IHttpClientFactory _httpClientFactory) : Controller
    {
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync($"Baskets/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultBasketDto>>(jsonData);
                return View(values);
            }
            return View(new List<ResultBasketDto>());
        }

        [HttpPost]
        public async Task<IActionResult> AddToBasket(CreateBasketDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Baskets", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return Ok();
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            return BadRequest(errorContent);
        }

        [HttpPost]
        public async Task<IActionResult> IncreaseCount(int id, int menuTableId)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.PostAsync($"Baskets/IncreaseCount/{id}", null);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index), new { id = menuTableId });
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> DecreaseCount(int id, int menuTableId)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.PostAsync($"Baskets/DecreaseCount/{id}", null);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index), new { id = menuTableId });
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int id, int menuTableId)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.DeleteAsync($"Baskets/{id}");
            return RedirectToAction(nameof(Index), new { id = menuTableId });
        }
    }
}
