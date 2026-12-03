using Microsoft.Extensions.Hosting;

namespace LibraTrack.Services;
public class ExpiredHold : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiredHold> _logger;

    public ExpiredHold(IServiceScopeFactory scopeFactory, ILogger<ExpiredHold> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var queue = scope.ServiceProvider.GetRequiredService<ReservationQueue>();
                await queue.ReleaseExpiredAsync();
                var reminders = scope.ServiceProvider.GetRequiredService<ReminderService>();
                await reminders.RunAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Releasing expired holds failed. Will retry next cycle.");
            }

            await Task.Delay(TimeSpan.FromMinutes(3), stoppingToken);
        }
    }
}
