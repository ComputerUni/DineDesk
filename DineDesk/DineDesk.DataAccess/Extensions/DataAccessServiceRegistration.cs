using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DineDesk.DataAccess.Extensions;

public static class DataAccessServiceRegistration
{
    public static void AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<AuditSaveChangesInterceptor>();
        services.AddDbContext<DineDeskContext>((sp, options) =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>());
        });
    }
}
