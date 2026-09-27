using CSharpFunctionalExtensions;
using Weltraum.Core.TransferModels.Account;

namespace Weltraum.Core.Dependencies.Services.External
{
    public interface IExternalAuthorizationSerivce
    {
        public Task<Result<ExternalUserData>> GetUserDataByID(string token);
    }
}