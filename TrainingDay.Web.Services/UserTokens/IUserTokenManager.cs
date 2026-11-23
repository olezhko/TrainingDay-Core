using TrainingDay.Common.Communication;
using TrainingDay.Web.Data.Results;
using TrainingDay.Web.Services.UserTokens.Models;

namespace TrainingDay.Web.Services.UserTokens;
public interface IUserTokenManager
{
    Task<List<UserTokenModel>> GetItemsAsync(int page, int pageSize, CancellationToken token);
    /// <summary>Removes a device token Firebase no longer accepts, with its link to a user. Does nothing if it is already gone.</summary>
    Task RemoveUnregisteredTokenAsync(int tokenId, CancellationToken token);
    /// <summary>Links the device token to the user. Fails with <see cref="UserTokenErrors.TokenNotFound"/> or <see cref="UserTokenErrors.UserNotFound"/>.</summary>
    Task<Result> ConnectTokenUser(MobileUserToken repo, CancellationToken token);
}