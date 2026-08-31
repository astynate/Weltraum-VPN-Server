using System.ComponentModel.DataAnnotations;

namespace Weltraum.Core.TransferModels.Account
{
    public record UserTransferModel
    (
         [Required][MaxLength(45)] string fullname,
         [Required][MaxLength(45)] string email,
         [MaxLength(45)] string? avatarPath,
         [Required][MaxLength(45)] string password
    );
}