using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TrainingDay.Web.Services.Notification;

/// <summary>Once a minute, sends the weight and workout push reminders that have become due.</summary>
public class PushReminderBackgroundService(IServiceProvider provider, ILogger<PushReminderBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Each run covers the time since the previous run, so a reminder time is neither skipped nor sent twice.
        var lastRunUtc = DateTime.UtcNow;
        using var timer = new PeriodicTimer(Interval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var nowUtc = DateTime.UtcNow;
            try
            {
                // The manager uses scoped services (DbContext), so it gets a new scope for each run.
                using var scope = provider.CreateScope();
                var reminderManager = scope.ServiceProvider.GetRequiredService<IPushReminderManager>();

                await reminderManager.SendDueRemindersAsync(lastRunUtc, nowUtc, stoppingToken);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // An unhandled exception here would stop the whole host.
                logger.LogError(e, "Push reminder run failed");
            }

            lastRunUtc = nowUtc;
        }
    }
}
