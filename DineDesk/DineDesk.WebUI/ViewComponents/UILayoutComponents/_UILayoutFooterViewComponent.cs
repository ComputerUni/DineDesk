using DineDesk.WebUI.Dtos.ContactDtos;
using DineDesk.WebUI.Dtos.SocialMediaDtos;
using DineDesk.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DineDesk.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutFooterViewComponent(IHttpClientFactory _httpClientFactory) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient("DineDeskApi");

            var contactTask = client.GetAsync("Contacts");
            var socialMediaTask = client.GetAsync("SocialMedias");

            await Task.WhenAll(contactTask, socialMediaTask);

            var viewModel = new FooterViewModel();

            if(contactTask.Result.IsSuccessStatusCode)
            {
                var contactJson = await contactTask.Result.Content.ReadAsStringAsync();
                var contacts = JsonConvert.DeserializeObject<List<ResultContactDto>>(contactJson);
                viewModel.Contact = contacts?.FirstOrDefault();
            }

            if (socialMediaTask.Result.IsSuccessStatusCode)
            {
                var socialMediaJson = await contactTask.Result.Content.ReadAsStringAsync();
                var socialMedias = JsonConvert.DeserializeObject<List<ResultSocialMediaDto>>(socialMediaJson);
                viewModel.SocialMedias = socialMedias;
            }

            return View(viewModel);
        }
    }
}
