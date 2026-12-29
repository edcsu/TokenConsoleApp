using Refit;

namespace TokenConsoleApp;

public record TokenRequest(
    [property: AliasAs("client_id")] string ClientId,
    [property: AliasAs("client_secret")] string ClientSecret)
{
    [AliasAs("grant_type")]
    public string GrantType { get; init; } = "client_credentials";

    // Left out of the request when null.
    [AliasAs("scope")]
    public string? Scope { get; init; }
}
