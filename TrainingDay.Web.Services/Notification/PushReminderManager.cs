using Microsoft.Extensions.Logging;
using TrainingDay.Common.Communication;
using TrainingDay.Web.Services.Extensions;
using TrainingDay.Web.Services.Firebase;
using TrainingDay.Web.Services.MobileTokens;
using TrainingDay.Web.Services.MobileTokens.Models;
using TrainingDay.Web.Services.UserTokens;

namespace TrainingDay.Web.Services.Notification;

public interface IPushReminderManager
{
    /// <summary>Sends the reminders whose local send time fell within (fromUtc, toUtc].</summary>
    Task SendDueRemindersAsync(DateTime fromUtc, DateTime toUtc, CancellationToken stoppingToken);
}

public class PushReminderManager(
    IMobileTokenManager mobileTokenManager,
    IPushMessageLocalizer localizer,
    IFirebaseService firebaseService,
    IUserTokenManager userTokenManager,
    ILogger<PushReminderManager> logger) : IPushReminderManager
{
    private const string Title = "TrainingDay";
    private static readonly TimeSpan WeightNotifyTime = new(8, 0, 0);
    private static readonly TimeSpan WorkoutNotifyTime = new(11, 0, 0);
    private static readonly TimeSpan WeightPeriod = TimeSpan.FromDays(7);
    private static readonly TimeSpan WorkoutPeriod = TimeSpan.FromDays(3);
    private static readonly TimeSpan DefaultZone = new(3, 0, 0);

    public async Task SendDueRemindersAsync(DateTime fromUtc, DateTime toUtc, CancellationToken stoppingToken)
    {
        // Zones are few, so pick the ones whose send time was reached and only load tokens from those zones.
        var zones = await mobileTokenManager.GetZonesAsync(stoppingToken);

        var weightZones = zones.Where(zone => IsTimeReached(fromUtc, toUtc, ParseOrDefault(zone), WeightNotifyTime)).ToList();
        if (weightZones.Count > 0)
        {
            var tokens = await mobileTokenManager.GetWithoutWeightSinceAsync(weightZones, toUtc - WeightPeriod, stoppingToken);
            await SendToAllAsync(tokens, PushMessageLocalizer.WeightMessage, PushNotificationItem.WeightType, PushNotificationItem.BodyControlPage, stoppingToken);
        }

        var workoutZones = zones.Where(zone => IsTimeReached(fromUtc, toUtc, ParseOrDefault(zone), WorkoutNotifyTime)).ToList();
        if (workoutZones.Count > 0)
        {
            var tokens = await mobileTokenManager.GetWithoutWorkoutSinceAsync(workoutZones, toUtc - WorkoutPeriod, stoppingToken);
            await SendToAllAsync(tokens, PushMessageLocalizer.WorkoutMessage, PushNotificationItem.WorkoutType, PushNotificationItem.TrainingsPage, stoppingToken);
        }
    }

    private async Task SendToAllAsync(IReadOnlyList<MobileTokenModel> tokens, string messageKey, string type, string page, CancellationToken stoppingToken)
    {
        // Two rows with the same device token would otherwise get the same push twice.
        foreach (var token in tokens.DistinctBy(item => item.Token))
        {
            try
            {
                await SendAsync(token, messageKey, type, page, stoppingToken);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // The run's time window moves on afterwards, so one bad token must not cost everyone else their reminder.
                logger.LogError(e, "Push reminder {Type} failed for token {TokenId}", type, token.Id);
            }
        }
    }

    private async Task SendAsync(MobileTokenModel token, string messageKey, string type, string page, CancellationToken stoppingToken)
    {
        var message = localizer.Get(token.ToLanguageCode(), messageKey);
        if (string.IsNullOrEmpty(message))
        {
            return;
        }

        var data = new PushNotificationItem()
        {
            Step1 = new PushNotificationItem.PushNotificationActionItem(
                PushNotificationItem.PushNotificationDataAction.OpenPage,
                page),
        };
        var sendResult = await firebaseService.SendMessageAsync(token.Token, Title, message, type, data);

        // Only drop tokens Firebase says are gone; transient errors (quota, unavailable) must not remove them.
        if (sendResult.Error == FirebaseErrors.TokenUnregistered)
        {
            await userTokenManager.RemoveUnregisteredTokenAsync(token.Id, stoppingToken);
        }
    }

    // The app sends signed offsets ("+03:00"); unsigned values ("03:00") may still be stored from older versions.
    public static TimeSpan ParseOrDefault(string zone)
    {
        if (DateTimeExtensions.TryParseZone(zone, out var result) || TimeSpan.TryParse(zone, out result))
        {
            return result;
        }

        return DefaultZone;
    }

    /// <summary>
    /// True when <paramref name="timeOfDay"/> in the given UTC offset fell within (fromUtc, toUtc].
    /// The window must be shorter than a day.
    /// </summary>
    public static bool IsTimeReached(DateTime fromUtc, DateTime toUtc, TimeSpan zone, TimeSpan timeOfDay)
    {
        var localTo = toUtc + zone;
        var target = localTo.Date + timeOfDay;
        if (target > localTo)
        {
            target = target.AddDays(-1);
        }

        return target > fromUtc + zone;
    }
}
