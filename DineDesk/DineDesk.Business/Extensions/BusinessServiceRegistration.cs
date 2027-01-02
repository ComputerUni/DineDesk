using DineDesk.Business.Abstract;
using DineDesk.Business.Concrete;
using DineDesk.Business.Options;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace DineDesk.Business.Extensions;

public static class BusinessServiceRegistration
{
    public static void AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAutoMapper(cfg => { }, Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
        services.Configure<EmailOptions>(configuration.GetSection(nameof(EmailOptions)));

        services.AddScoped<IAboutService, AboutService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IDiscountService, DiscountService>();
        services.AddScoped<IFeatureService, FeatureService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISocialMediaService, SocialMediaService>();
        services.AddScoped<ITestimonialService, TestimonialService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderDetailService, OrderDetailService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IMoneyCaseService, MoneyCaseService>();
        services.AddScoped<IMenuTableService, MenuTableService>();
        services.AddScoped<IBasketService, BasketService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IMessageService, MessageService>();
        
    }
}
