namespace TokenConsoleApp;

public class AuthSettings
{
    public const string ConfigurationName = "Authentication";

    public required string Authority { get; set; }
    public string? ApiName { get; set; }
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public string? AccessScope { get; set; }
}
