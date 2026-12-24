namespace DineDesk.WebUI.Extensions
{
    public static class WebUIServiceRegistration
    {
        public static void AddWebUIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient("DineDeskApi", client =>
            {
                client.BaseAddress = new Uri(configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7088/api/");
            });
        }
    }
}
