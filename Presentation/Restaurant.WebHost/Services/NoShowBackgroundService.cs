using Restaurant.Application.Services.Abstractions;

namespace Restaurant.WebHost.Services;

public class NoShowBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<NoShowBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var reservationService = scope.ServiceProvider
                    .GetRequiredService<IReservationApplicationService>();

                var expiredCount = await reservationService.ExpireNoShowModelsAsync(
                    DateTime.UtcNow,
                    stoppingToken);

                if (expiredCount > 0)
                    logger.LogInformation("Аннулировано неявившихся броней: {Count}", expiredCount);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Ошибка при аннулировании неявившихся броней");
            }
        }
    }
}
