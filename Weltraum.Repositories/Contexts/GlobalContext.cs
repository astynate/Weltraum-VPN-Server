using Weltraum.Core.Models.Account;
using Weltraum.Core.Models.Email;
using Microsoft.EntityFrameworkCore;

namespace Weltraum.Repositories.Contexts
{
    public class GlobalContext : DatabaseContextBase
    {
        public DbSet<Core.Models.Account.Account> Accounts { get; set; } = null!;
        public DbSet<AccountConfirmation> Confirmations { get; set; } = null!;
        public DbSet<AccountSession> Sessions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}