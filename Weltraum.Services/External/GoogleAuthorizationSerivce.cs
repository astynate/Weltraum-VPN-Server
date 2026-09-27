using CSharpFunctionalExtensions;
using Google.Apis.Auth;
using Weltraum.Core;
using Weltraum.Core.Dependencies.Services.External;
using Weltraum.Core.TransferModels.Account;

namespace Weltraum.Services.External
{
    public class GoogleAuthentificationService : IExternalAuthorizationSerivce
    {
        public async Task<Result<ExternalUserData>> GetUserDataByID(string token)
        {
            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(token,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience =
                        [
                            Configuration.GoogleClientId
                        ]
                    });

                return Result.Success(new ExternalUserData
                {
                    Provider = "Google",
                    ProviderId = payload.Subject,
                    Email = payload.Email,
                    FullName = payload.Name,
                    AvatarUrl = payload.Picture
                });
            }
            catch (InvalidJwtException)
            {
                return Result.Failure<ExternalUserData>("Invalid Google ID token.");
            }
        }
    }
}
