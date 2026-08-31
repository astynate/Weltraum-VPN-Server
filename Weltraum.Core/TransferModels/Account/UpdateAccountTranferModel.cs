namespace Weltraum.Server.TransferModels.Account
{
    public record UpdateAccountTranferModel 
    (
        string? name,
        string? surname,
        string? nickname,
        string? avatar,
        string? description,
        DateOnly? dateOfBirth
    );
}