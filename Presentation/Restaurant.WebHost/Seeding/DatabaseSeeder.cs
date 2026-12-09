using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.EntityFramework.Data;
using Restaurant.ValueObjects;

namespace Restaurant.WebHost.Seeding;

public static class DatabaseSeeder
{
    public static IHost SeedDatabase(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (context.Clients.Any() || context.Tables.Any())
            return host;

        var clients = new[]
        {
            new Client(new PersonName("Иван Иванов"), new Phone("+79001112233")),
            new Client(new PersonName("Мария Смирнова"), new Phone("+79004445566"))
        };

        var tables = new[]
        {
            new Table(1, 1, 2, TimeSpan.FromHours(10), TimeSpan.FromHours(22)),
            new Table(2, 2, 4, TimeSpan.FromHours(10), TimeSpan.FromHours(22)),
            new Table(3, 3, 6, TimeSpan.FromHours(12), TimeSpan.FromHours(23))
        };

        context.Clients.AddRange(clients);
        context.Tables.AddRange(tables);
        context.SaveChanges();

        return host;
    }
}
