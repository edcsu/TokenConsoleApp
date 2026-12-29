using Refit;

namespace TokenConsoleApp;

public interface IAuthApi
{
    [Post("/connect/token")]
    [Headers("Accept: application/json")]
    Task<TokenResponse> GetTokenAsync(
        [Body(BodySerializationMethod.UrlEncoded)] TokenRequest request,
        CancellationToken cancellationToken);
}
