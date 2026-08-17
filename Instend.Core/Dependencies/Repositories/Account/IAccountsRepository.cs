using CSharpFunctionalExtensions;
using Instend_Version_2._0._0.Server.TransferModels.Account;

namespace Instend.Core.Dependencies.Repositories.Account
{
    public interface IAccountsRepository
    {
        Task<Models.Account.Account?> GetByIdAsync(Guid id);

        Task<Models.Account.Account?> GetByEmailAsync(string email);

        Task Confirm(string email);

        Task AddAsync(Models.Account.Account user);

        Task Update(Guid userId, Core.Models.Account.Account account, UpdateAccountTranferModel updateAccountTranferModel);

        Task<Result> RecoverPassword(Guid user, string password);
    }
}