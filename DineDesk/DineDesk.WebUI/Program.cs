using DineDesk.WebUI.Extensions;
using DineDesk.WebUI.Handlers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<JwtTokenHandler>();
builder.Services.AddHttpClient("DineDeskApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7088/api/");
}).AddHttpMessageHandler<JwtTokenHandler>();

builder.Services.AddControllersWithViews();

builder.Services.AddWebUIServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
