using System.ComponentModel.DataAnnotations;

namespace Weltraum.Core.TransferModels.Account
{
    public record UserTransferModel
    (
         [Required][MaxLength(100)] string fullname,
         [Required][MaxLength(45)] string email,
         [MaxLength(200)] string? avatarPath,
         [MaxLength(45)] string? password
    );
}