using TrainingDay.Common.Communication;
using TrainingDay.Web.Data.Results;

namespace TrainingDay.Web.Services.Firebase
{
    public interface IFirebaseService
    {
        /// <summary>Sends a push to one device. Fails with <see cref="FirebaseErrors.TokenUnregistered"/> or <see cref="FirebaseErrors.SendFailed"/>.</summary>
        Task<Result> SendMessageAsync(string token, string title, string body, string type, PushNotificationItem pushData);
        Task SendGroupMessageAsync(List<string> tokens, string title, string body, string type, PushNotificationItem pushData);
    }
}
