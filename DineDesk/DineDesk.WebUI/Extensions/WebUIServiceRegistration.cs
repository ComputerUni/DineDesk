using Microsoft.AspNetCore.Authentication.Cookies;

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

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Error/AccessDenied";
                    options.Cookie.Name = "DineDeskAuthCookie";
                    options.Cookie.HttpOnly = true;
                });
        }
    }
}
