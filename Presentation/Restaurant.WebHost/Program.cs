using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Restaurant.Application.Services;
using Restaurant.Application.Services.Abstractions;
using Restaurant.Application.Services.Mapping;
using Restaurant.Domain.Repositories.Abstractions;
using Restaurant.Domain.Services;
using Restaurant.Infrastructure.EntityFramework.Data;
using Restaurant.Infrastructure.EntityFramework.RepositoriesEF;
using Restaurant.WebHost.Helpers;
using Restaurant.WebHost.Mapping;
using Restaurant.WebHost.Middlewares;
using Restaurant.WebHost.Seeding;
using Restaurant.WebHost.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string for ApplicationDbContext is not configured.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsql =>
    {
        npgsql.MigrationsAssembly("Restaurant.Infrastructure.EntityFramework");
    });
});

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ITableRepository, TableRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<ReservationService>();

builder.Services.AddScoped<IClientApplicationService, ClientApplicationService>();
builder.Services.AddScoped<ITableApplicationService, TableApplicationService>();
builder.Services.AddScoped<IReservationApplicationService, ReservationApplicationService>();

builder.Services.AddSingleton<IMapper>(serviceProvider =>
{
    var loggerFactory = serviceProvider.GetRequiredService<ILoggerFactory>();
    var configuration = new MapperConfiguration(config =>
    {
        config.AddProfile<ApplicationProfile>();
        config.AddProfile<PresentationProfile>();
    }, loggerFactory);

    return configuration.CreateMapper();
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Restaurant booking API",
        Description = "API бронирования столиков. Администратора нет: бронь подтверждается автоматически, клиент передаётся через ClientId."
    });
});

builder.Services.AddHostedService<NoShowBackgroundService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.MigrateDatabase<ApplicationDbContext>();
app.SeedDatabase();

app.Run();

public partial class Program;
