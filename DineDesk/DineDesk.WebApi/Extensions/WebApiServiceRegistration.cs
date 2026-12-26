using DineDesk.WebApi.Filters;

namespace DineDesk.WebApi.Extensions
{
    public static class WebApiServiceRegistration
    {
        public static void AddWebApiServiceRegistration(this IServiceCollection services)
        {
            services.AddScoped<ValidationFilter>();

            services.AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
            });

            services.AddCors(opt =>
            {
                opt.AddPolicy("CorsPolicy", services =>
                {
                    services.AllowAnyHeader()
                    .AllowAnyMethod()
                    .SetIsOriginAllowed((host) => true)
                    .AllowCredentials();
                });
            });

            services.AddSignalR();
        }
    }
}
