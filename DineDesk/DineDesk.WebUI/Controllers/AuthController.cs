using DineDesk.WebUI.Dtos.AuthDtos;
using DineDesk.WebUI.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace DineDesk.WebUI.Controllers
{
    public class AuthController(IHttpClientFactory _httpClientFactory) : Controller
    {

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Auths/register", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Kayıt başarılı! E-posta adresinize gönderilen 6 haneli kodu giriniz.";
                return RedirectToAction(nameof(ConfirmEmail), new { email = dto.Email });
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);

            return View(dto);
        }

        [HttpGet]
        public IActionResult ConfirmEmail(string email)
        {
            return View(new ConfirmEmailDto { Email = email });
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Auths/confirm-email", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> ResendCode(string email)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var responseMessage = await client.PostAsync($"Auths/resend-code?email={email}", null);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Doğrulama kodu tekrar gönderildi.";
            }
            else
            {
                var errorContent = await responseMessage.Content.ReadAsStringAsync();
                TempData["ErrorMessage"] = errorContent;
            }

            return RedirectToAction(nameof(ConfirmEmail), new { email });
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Auths/login", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                var responseData = await responseMessage.Content.ReadAsStringAsync();
                var token = JObject.Parse(responseData)["data"]?.ToString();
                if (!string.IsNullOrEmpty(token))
                {
                    var user = await HttpContext.SignInWithJwtAsync(token);

                    if (user.IsInRole("Admin"))
                    {
                        return RedirectToAction("Index", "Statistic");
                    }

                    return RedirectToAction("Index", "Default");
                }
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Auths/forgot-password", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Şifre sıfırlama kodu e-posta adresinize gönderildi.";
                return RedirectToAction(nameof(ResetPassword), new { email = dto.Email });
            }
            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View(dto);
        }

        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            return View(new ResetPasswordDto { Email = email });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");
            var jsonData = JsonConvert.SerializeObject(dto);
            var stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("Auths/reset-password", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Parolanız başarıyla güncellendi.";
                return RedirectToAction(nameof(Login));
            }

            var errorContent = await responseMessage.Content.ReadAsStringAsync();
            ModelState.AddApiErrors(errorContent);
            return View(dto);
        }
    }
}
