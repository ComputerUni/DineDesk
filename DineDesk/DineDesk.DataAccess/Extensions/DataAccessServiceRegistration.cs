using DineDesk.DataAccess.Concrete;
using DineDesk.DataAccess.Interceptors;
using DineDesk.DataAccess.Repositories.AboutRepositories;
using DineDesk.DataAccess.Repositories.BasketRepositories;
using DineDesk.DataAccess.Repositories.BookingRepositories;
using DineDesk.DataAccess.Repositories.CategoryRepositories;
using DineDesk.DataAccess.Repositories.ContactRepositories;
using DineDesk.DataAccess.Repositories.DiscountRepositories;
using DineDesk.DataAccess.Repositories.ExpenseRepositories;
using DineDesk.DataAccess.Repositories.FeatureRepositories;
using DineDesk.DataAccess.Repositories.GenericRepositories;
using DineDesk.DataAccess.Repositories.MenuTableRepositories;
using DineDesk.DataAccess.Repositories.MessageRepositories;
using DineDesk.DataAccess.Repositories.MoneyCaseRepositories;
using DineDesk.DataAccess.Repositories.NotificationRepositories;
using DineDesk.DataAccess.Repositories.OrderDetailRepositories;
using DineDesk.DataAccess.Repositories.OrderRepositories;
using DineDesk.DataAccess.Repositories.ProductRepositories;
using DineDesk.DataAccess.Repositories.SocialMediaRepositories;
using DineDesk.DataAccess.Repositories.TestimonialRepositories;
using DineDesk.DataAccess.UnitOfWorks;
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

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IAboutRepository, AboutRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IFeatureRepository, FeatureRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
        services.AddScoped<ITestimonialRepository, TestimonialRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
        services.AddScoped<IMoneyCaseRepository, MoneyCaseRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IMenuTableRepository, MenuTableRepository>();
        services.AddScoped<IBasketRepository, BasketRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
    }
}
