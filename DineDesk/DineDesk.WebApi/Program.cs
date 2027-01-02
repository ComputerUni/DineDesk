using DineDesk.Business.Extensions;
using DineDesk.DataAccess.Extensions;
using DineDesk.WebApi.Extensions;
using DineDesk.WebApi.Hubs;
using DineDesk.WebApi.SeedData;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDataAccessServices(builder.Configuration);
builder.Services.AddBusinessServices(builder.Configuration);
builder.Services.AddWebApiServiceRegistration();
builder.Services.AddIdentityServices();
builder.Services.AddJwtAuthentication(builder.Configuration);


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
await IdentitySeed.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors("CorsPolicy");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHub<DineDeskHub>("/dinedeskhub");
app.MapHub<ChatHub>("/chathub");

app.Run();
