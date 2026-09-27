namespace Weltraum.Core.TransferModels.Account
{
    public class ExternalAuthorizationModel
    {
        public string Provider { get; set; } = null!;
        public string Token { get; set; } = null!;
    }
}