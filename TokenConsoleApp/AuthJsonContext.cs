using System.Text.Json.Serialization;

namespace TokenConsoleApp;

[JsonSerializable(typeof(TokenResponse))]
internal partial class AuthJsonContext : JsonSerializerContext;
