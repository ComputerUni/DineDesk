using DineDesk.WebUI.Dtos.ProfileDtos;
using DineDesk.WebUI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace DineDesk.WebUI.Controllers
{
    [Authorize]
    public class ProfileController(IHttpClientFactory _httpClientFactory) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.GetAsync("Users/profile");
            if (!responseMessage.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] = "Profil bilgileri yüklenemedi.";
                return RedirectToAction("Index", "Default");
            }
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var dataToken = JObject.Parse(jsonData)["data"];
            var values = dataToken?.ToObject<UpdateProfileDto>();
            return View(values);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("Users/profile", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Profil bilgileriniz başarıyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Users/change-password", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Şifreniz başarıyla değiştirildi.";
                return RedirectToAction(nameof(Index));
            }
            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            TempData["ErrorMessage"] = "Şifre güncellenemedi. Mevcut şifrenizi ve kuralları kontrol edin.";
            return RedirectToAction(nameof(Index));
        }
    }
}
