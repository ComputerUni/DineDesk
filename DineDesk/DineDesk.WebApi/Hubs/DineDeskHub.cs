using DineDesk.Business.Abstract;
using Microsoft.AspNetCore.SignalR;

namespace DineDesk.WebApi.Hubs
{
    public class DineDeskHub(ICategoryService _categoryService, IProductService _productService, IOrderService _orderService, IMoneyCaseService _moneyCaseService, IMenuTableService _menuTableService, IExpenseService _expenseService, IBookingService _bookingService, INotificationService _notificationService) : Hub
    {
        public async Task SendCategoryCount()
        {
            var value = await _categoryService.GetCategoryCountAsync();
            await Clients.All.SendAsync("ReceiveCategoryCount", value);
        }

        public async Task SendActiveCategoryCount()
        {
            var value = await _categoryService.GetActiveCategoryCount();
            await Clients.All.SendAsync("ReceiveActiveCategoryCount", value);
        }

        public async Task SendPassiveCategoryCount()
        {
            var value = await _categoryService.GetPassiveCategoryCount();
            await Clients.All.SendAsync("ReceivePassiveCategoryCount", value);
        }

        public async Task SendProductCount()
        {
            var value = await _productService.GetProductCountAsync();
            await Clients.All.SendAsync("ReceiveProductCount", value);
        }

        public async Task SendHamburgerCount()
        {
            var value = await _productService.GetProductCountByCategoryNameHamburger();
            await Clients.All.SendAsync("ReceiveHamburgerCount", value);
        }

        public async Task SendPizzaCount()
        {
            var value = await _productService.GetProductCountByCategoryNamePizza();
            await Clients.All.SendAsync("ReceivePizzaCount", value);
        }

        public async Task SendAverageProductPrice()
        {
            var value = await _productService.GetAverageProductPrice();
            await Clients.All.SendAsync("ReceiveAverageProductPrice", value.ToString("0.00") + "₺");
        }

        public async Task SendProductNameByMaxPrice()
        {
            var value = await _productService.GetProductNameByMaxPrice();
            await Clients.All.SendAsync("ReceiveProductNameByMaxPrice", value);
        }

        public async Task SendProductNameByMinPrice()
        {
            var value = await _productService.GetProductNameByMinPrice();
            await Clients.All.SendAsync("ReceiveProductNameByMinPrice", value);
        }

        public async Task SendAverageHamburgerPrice()
        {
            var value = await _productService.GetAverageHamburgerPrice();
            await Clients.All.SendAsync("ReceiveAverageHamburgerPrice", value.ToString("0.00") + "₺");
        }

        public async Task SendTotalOrderCount()
        {
            var value = await _orderService.GetTotalOrderCount();
            await Clients.All.SendAsync("ReceiveTotalOrderCount", value);
        }

        public async Task SendActiveOrderCount()
        {
            var value = await _orderService.GetActiveOrderCount();
            await Clients.All.SendAsync("ReceiveActiveOrderCount", value);
        }

        public async Task SendLastOrderPrice()
        {
            var value = await _orderService.GetLastOrderPrice();
            await Clients.All.SendAsync("ReceiveLastOrderPrice", value.ToString("0.00") + "₺");
        }

        public async Task SendTotalMoneyCaseAmount()
        {
            var value = await _moneyCaseService.GetTotalMoneyCaseAmount();
            await Clients.All.SendAsync("ReceiveTotalMoneyCaseAmount", value.ToString("0.00") + "₺");
        }

        public async Task SendTodayTotalPrice()
        {
            var value = await _orderService.GetTodayTotalPrice();
            await Clients.All.SendAsync("ReceiveTodayTotalPrice", value.ToString("0.00") + "₺");
        }

        public async Task SendMenuTableCount()
        {
            var value = await _menuTableService.GetMenuTableCount();
            await Clients.All.SendAsync("ReceiveMenuTableCount", value);
        }

        public async Task SendTotalExpenseAmount()
        {
            var value = await _expenseService.GetTotalExpenseAmount();
            await Clients.All.SendAsync("ReceiveTotalExpenseAmount", value.ToString("0.00") + "₺");
        }

        public async Task SendTodayExpenseAmount()
        {
            var value = await _expenseService.GetTodayExpenseAmount();
            await Clients.All.SendAsync("ReceiveTodayExpenseAmount", value.ToString("0.00") + "₺");
        }

        public async Task SendAverageExpenseAmount()
        {
            var value = await _expenseService.GetAverageExpenseAmount();
            await Clients.All.SendAsync("ReceiveAverageExpenseAmount", value.ToString("0.00") + "₺");
        }

        public async Task SendLastExpenseAmount()
        {
            var value = await _expenseService.GetLastExpenseAmount();
            await Clients.All.SendAsync("ReceiveLastExpenseAmount", value.ToString("0.00") + "₺");
        }

        public async Task GetBookingList()
        {
            var values = await _bookingService.GetAllAsync();
            await Clients.All.SendAsync("ReceiveBookingList", values);
        }
        public async Task SendNotification()
        {
            var value = await _notificationService.NotificationCountByStatusFalse();
            await Clients.All.SendAsync("ReceiveNotificationCountByFalse", value);

            var notificationListByFalse = await _notificationService.GetAllNotificationByFalse();
            await Clients.All.SendAsync("ReceiveNotificationListByFalse", notificationListByFalse);
        }

        public async Task GetMenuTableStatus()
        {
            var value = await _menuTableService.GetAllAsync();
            await Clients.All.SendAsync("ReceiveMenuTableStatus", value);
        }

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

    }
}
