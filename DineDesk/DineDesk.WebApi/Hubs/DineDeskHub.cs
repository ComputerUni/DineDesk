using DineDesk.Business.Abstract;
using Microsoft.AspNetCore.SignalR;

namespace DineDesk.WebApi.Hubs
{
    public class DineDeskHub(ICategoryService _categoryService) : Hub
    {
        public async Task SendCategoryCount()
        {
            var value = await _categoryService.GetCategoryCountAsync();
            await Clients.All.SendAsync("ReceiveCategoryCount", value);
        }
    }
}
