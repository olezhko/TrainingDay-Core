using TrainingDay.Common.Communication;
using TrainingDay.Web.Data.Results;
using TrainingDay.Web.Services.MobileTokens.Models;

namespace TrainingDay.Web.Services.MobileTokens;

public interface IMobileTokenManager
{
    /// <summary>Adds the device token, or updates its language, zone and last-seen time if it is already known.</summary>
    Task RegisterAsync(FirebaseTokenDto firebaseToken, CancellationToken token);

    /// <summary>Records an app action for the device. Fails with <see cref="MobileTokenErrors.NotFound"/>.</summary>
    Task<Result> RecordActionAsync(MobileActionDto action, CancellationToken token);

    /// <param name="lastActiveDays">Only tokens seen within this many days; null for all.</param>
    Task<IReadOnlyList<MobileTokenModel>> GetAllAsync(int? lastActiveDays, CancellationToken token);

    /// <summary>Fails with <see cref="MobileTokenErrors.NotFound"/>.</summary>
    Task<Result<MobileTokenModel>> GetAsync(string mobileToken, CancellationToken token);

    /// <summary>Returns the removed token. Fails with <see cref="MobileTokenErrors.NotFound"/>.</summary>
    Task<Result<MobileTokenModel>> DeleteAsync(string mobileToken, CancellationToken token);

    /// <summary>The distinct UTC offsets ("+03:00", ...) of all registered devices.</summary>
    Task<IReadOnlyList<string>> GetZonesAsync(CancellationToken token);

    /// <summary>Devices in <paramref name="zones"/> with no weight entry after <paramref name="sinceUtc"/>.</summary>
    Task<IReadOnlyList<MobileTokenModel>> GetWithoutWeightSinceAsync(IReadOnlyCollection<string> zones, DateTime sinceUtc, CancellationToken token);

    /// <summary>Devices in <paramref name="zones"/> with no workout after <paramref name="sinceUtc"/>.</summary>
    Task<IReadOnlyList<MobileTokenModel>> GetWithoutWorkoutSinceAsync(IReadOnlyCollection<string> zones, DateTime sinceUtc, CancellationToken token);

    /// <summary>Removes tokens that never reported a last-seen time.</summary>
    Task RemoveUnusedAsync(CancellationToken token);
}
