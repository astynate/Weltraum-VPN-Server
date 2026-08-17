using CSharpFunctionalExtensions;
using CSharpFunctionalExtensions.ValueTasks;
using Instend.Core.Dependencies.Repositories.Account;
using Instend.Core.Dependencies.Services.Internal.Services;
using Instend.Repositories.Contexts;
using Instend_Version_2._0._0.Server.TransferModels.Account;
using Microsoft.EntityFrameworkCore;

namespace Instend.Repositories.Repositories
{
    public class AccountsRepository : IAccountsRepository
    {
        private readonly GlobalContext _context = null!;

        private readonly IEncryptionService _encryptionService;


        public AccountsRepository
        (
            GlobalContext context, 
            IEncryptionService encryptionService
        )
        {
            _context = context;
            _encryptionService = encryptionService;
        }

        public async Task AddAsync(Core.Models.Account.Account account)
        {
            account.HashPassword(_encryptionService);

            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Result> RecoverPassword(Guid userId, string password)
        {
            if (userId == Guid.Empty || string.IsNullOrEmpty(password))
                return Result.Failure("Invalid data");

            var account = await GetByIdAsync(userId);

            if (account == null)
                return Result.Failure("User not found");

            var userRecoverPasswordResult = account
                .RecoverPassword(_encryptionService, password);

            if (userRecoverPasswordResult.IsFailure)
                return Result.Failure(userRecoverPasswordResult.Error);

            await _context.Accounts
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(u => u
                    .SetProperty(property => property.Password, account.Password));

            await _context.SaveChangesAsync();
            
            return Result.Success();
        }

        public async Task Update(Guid userId, Core.Models.Account.Account account, UpdateAccountTranferModel accountTransferModel)
        {
            if (string.IsNullOrEmpty(accountTransferModel.name))
                return;

            if (string.IsNullOrEmpty(accountTransferModel.surname))
                return;

            if (string.IsNullOrEmpty(accountTransferModel.nickname))
                return;

            await _context.Accounts.AsNoTracking()
                .Where(u => u.Id == userId)
                    .ExecuteUpdateAsync(user => user
                        .SetProperty(p => p.FullName, accountTransferModel.name));

            await _context.SaveChangesAsync();
        }

        public async Task Confirm(string email)
        {
            await _context.Accounts
                .Where(x => x.Email == email)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(p => p.IsConfirmed, true));
        }

        public async Task<Core.Models.Account.Account?> GetByIdAsync(Guid id)
        {
            return await _context.Accounts
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<Core.Models.Account.Account?> GetByEmailAsync(string email)
        {
            return await _context.Accounts
                .Where(x => x.Email == email)
                .FirstOrDefaultAsync();
        }
    }
}