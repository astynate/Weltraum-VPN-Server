using Weltraum.Core.Models.Account;

namespace Weltraum.Repositories.Repositories
{
    public interface ISessionsRepository
    {
        Task AddSessionAsync(AccountSession session);
        Task<AccountSession?> GetSessionByTokenAndUserId(Guid userId, string token);
        Task<List<AccountSession>> GetSessionsByUserId(Guid userId);
    }
}