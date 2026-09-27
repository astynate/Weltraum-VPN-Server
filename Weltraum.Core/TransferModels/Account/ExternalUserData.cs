namespace Weltraum.Core.TransferModels.Account
{
    public class ExternalUserData
    {
        public string Provider { get; init; } = null!;
        public string ProviderId { get; init; } = null!;
        public string? Email { get; init; }
        public string? FullName { get; init; }
        public string? AvatarUrl { get; init; }
    }
}