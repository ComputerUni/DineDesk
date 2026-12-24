using DineDesk.WebUI.Dtos.CategoryDtos;
using DineDesk.WebUI.Dtos.ProductDtos;
using DineDesk.WebUI.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;

namespace DineDesk.WebUI.Controllers
{
    public class ProductController(IHttpClientFactory _httpClientFactory) : Controller
    {

        private async Task LoadCategoriesAsync()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync("Categories");
            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);

                ViewBag.Categories = values.Select(x => new SelectListItem
                {
                    Text = x.Name,
                    Value = x.Id.ToString()
                }).ToList();
                return;
            }
        }


        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync("Products/ProductListWithCategory");

            if(responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);
                return View(values);
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateProduct()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Products", stringContent);
            if(responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View(dto);
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.DeleteAsync($"Products/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View();
        }
        public async Task<IActionResult> UpdateProduct(int id)
        {
            await LoadCategoriesAsync();
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync($"Products/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateProductDto>(jsonData);
                return View(values);
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("Products", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);

            return View(dto);
        }
    }
}
