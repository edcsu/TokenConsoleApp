using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using TokenConsoleApp;

Console.WriteLine("Getting token from AuthService");

// Settings come from appsettings.json, and env vars can override them.
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();

var settings = config.GetRequiredSection(AuthSettings.ConfigurationName).Get<AuthSettings>()
    ?? throw new InvalidOperationException("Authentication settings are missing");

var services = new ServiceCollection();
services.AddRefitGeneratedClient<IAuthApi>(AuthJsonContext.Default)
    .ConfigureHttpClient(client => client.BaseAddress = new Uri(settings.Authority));

await using var provider = services.BuildServiceProvider();
var authApi = provider.GetRequiredService<IAuthApi>();

// Ctrl+C cancels the request.
using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

Console.WriteLine($"Accessing: {settings.Authority}");

try
{
    var request = new TokenRequest(settings.ClientId, settings.ClientSecret)
    {
        Scope = string.IsNullOrWhiteSpace(settings.AccessScope) ? null : settings.AccessScope
    };
    var token = await authApi.GetTokenAsync(request, cancellation.Token);

    Console.WriteLine($"Access token: {token.AccessToken}");
    Console.WriteLine($"Expires In: {token.ExpiresIn} seconds");
    Console.WriteLine($"TokenType: {token.TokenType}");
    Console.WriteLine($"Scope: {token.Scope}");
}
catch (ApiException ex)
{
    Console.WriteLine(ex.StatusCode);
    Console.WriteLine(ex.Content);
    throw;
}
