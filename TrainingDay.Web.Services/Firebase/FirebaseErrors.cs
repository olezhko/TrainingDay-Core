using TrainingDay.Web.Data.Results;

namespace TrainingDay.Web.Services.Firebase;

public static class FirebaseErrors
{
    /// <summary>Firebase no longer accepts the device token (app uninstalled, or the token belongs to another sender).</summary>
    public static readonly Error TokenUnregistered = Error.NotFound("Firebase.TokenUnregistered", "The device token is no longer registered.");

    /// <summary>Sending failed for another reason (quota, service unavailable, ...); the token may still be valid.</summary>
    public static readonly Error SendFailed = Error.Failure("Firebase.SendFailed", "The push notification could not be sent.");

    /// <summary>
    ///     Represents a failure indicating that the Firebase device token is null or empty.
    /// </summary>
    public static readonly Result TokenEmpty = Error.Failure("Firebase.TokenEmpty", "The device token is null or empty.");
}
