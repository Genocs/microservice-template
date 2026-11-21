using Genocs.Common.Dependency;

namespace Genocs.Microservice.Template.Application.Identity.Tokens;

public interface ITokenService : ITransientDependency
{
    Task<TokenResponse> GetTokenAsync(TokenRequest request, string ipAddress, CancellationToken cancellationToken);

    Task<TokenResponse> RefreshTokenAsync(RefreshTokenRequest request, string ipAddress);
}