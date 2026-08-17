using CSharpFunctionalExtensions;

namespace Weltraum.Core.Dependencies.Services.Internal.Handlers
{
    public interface IRequestHandler
    {
        Result<string> GetUserId(string? authorizationHeader);
    }
}