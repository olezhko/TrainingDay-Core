using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using TrainingDay.Common.Communication;
using TrainingDay.Web.Data.Results;

namespace TrainingDay.Web.Services.Firebase;

public class FirebaseService(ILogger<FirebaseService> logger) : IFirebaseService
{
    public async Task<Result> SendMessageAsync(string token, string title, string body, string type, PushNotificationItem pushData = null)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            logger.LogWarning($"SendNotification failed: token is null or empty. {type} {body}");
            return FirebaseErrors.TokenEmpty;
        }

        var data = new Dictionary<string, string>
        {
            {nameof(title), title},
            {nameof(body), body},
            {nameof(type), type},
            {nameof(pushData), JsonConvert.SerializeObject(pushData)}
        };

        try
        {
            var message = new Message()
            {
                Notification = new FirebaseAdmin.Messaging.Notification()
                {
                    Title = title,
                    Body = body,
                },
                Token = token,
                Data = data,
            };
            await FirebaseMessaging.DefaultInstance.SendAsync(message);

            logger.LogInformation($"SendNotification {token} {type} {body}");
            return Result.Success();
        }
        catch (FirebaseMessagingException ex) when (ex.MessagingErrorCode is MessagingErrorCode.Unregistered or MessagingErrorCode.SenderIdMismatch)
        {
            return FirebaseErrors.TokenUnregistered;
        }
        catch (Exception exp)
        {
            logger.LogError(exp.ToString());
            return FirebaseErrors.SendFailed;
        }
    }

    public async Task SendGroupMessageAsync(List<string> tokens, string title, string body, string type, PushNotificationItem pushData)
    {
        var data = new Dictionary<string, string>
        {
            {nameof(title), title},
            {nameof(body), body},
            {nameof(type), type},
            {nameof(pushData), JsonConvert.SerializeObject(pushData)}
        };

        try
        {
            var message = new MulticastMessage()
            {
                Notification = new FirebaseAdmin.Messaging.Notification()
                {
                    Title = title,
                    Body = body,
                },
                Tokens = tokens,
                Data = data,
            };
            await FirebaseMessaging.DefaultInstance.SendMulticastAsync(message);

            logger.LogInformation($"SendNotification Group {type} {body}");
        }
        catch (Exception exp)
        {
            logger.LogError(exp.ToString());
        }
    }
}
