using Weltraum.Core;
using System.ComponentModel.DataAnnotations;

namespace Weltraum.Server.TransferModels.Account
{
    public class AccountAccessTransferModel
    {
        [Required] public string? Id { get; set; }
        [Required] public Configuration.EntityRoles Ability { get; set; }
    }
}