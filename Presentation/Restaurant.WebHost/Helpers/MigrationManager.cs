using Microsoft.EntityFrameworkCore;

namespace Restaurant.WebHost.Helpers;

public static class MigrationManager
{
    public static IHost MigrateDatabase<TContext>(this IHost host)
        where TContext : DbContext
    {
        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        context.Database.Migrate();
        return host;
    }
}
