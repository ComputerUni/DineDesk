using DineDesk.Entity.Common;
using DineDesk.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DineDesk.DataAccess.Concrete;

public class DineDeskContext(DbContextOptions options) : DbContext(options)
{

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Expense>()
            .ToTable(tb => tb.UseSqlOutputClause(false));

        foreach(var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if(typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(DineDeskContext).GetMethod(nameof(SoftDeleteFilter), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(entityType.ClrType);
                method.Invoke(null, new object[] { modelBuilder });
            }
        } 
    }

    private static void SoftDeleteFilter<T>(ModelBuilder builder) where T : BaseEntity
    {
        builder.Entity<T>().HasQueryFilter(x => !x.IsDeleted);
    }

    public DbSet<About> Abouts { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<Feature> Features { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<SocialMedia> SocialMedias { get; set; }
    public DbSet<Testimonial> Testimonials { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<MoneyCase> MoneyCases { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<MenuTable> MenuTables { get; set; }
    public DbSet<Basket> Baskets { get; set; }
    public DbSet<Notification> Notifications { get; set; }
}
