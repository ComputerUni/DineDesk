using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DineDesk.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static void AddBusinessServices(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
