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


        }
    }
}
