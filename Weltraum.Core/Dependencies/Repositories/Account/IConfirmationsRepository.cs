using CSharpFunctionalExtensions;
using Weltraum.Core.Dependencies.Services.Internal.Services;
using Weltraum.Core.Models.Email;

namespace Weltraum.Core.Dependencies.Repositories.Account
{
    public interface IConfirmationsRepository
    {
        Task<Result<AccountConfirmation>> GetByLinkAsync(Guid link);

        Task<Result<AccountConfirmation>> GetByEmailAsync(string email);

        Task<Result> AddAsync(AccountConfirmation confirmation);

        Task<Result> DeleteAsync(AccountConfirmation confirmation);
        Task<Result<AccountConfirmation>> UpdateByLinkAsync(IEncryptionService encryptionService, string link);
    }
}