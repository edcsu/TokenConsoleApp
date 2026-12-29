# TokenConsoleApp

A small .NET 10 console app that gets an access token using the OAuth 2.0 client credentials flow, with [Refit](https://github.com/reactiveui/refit) as the HTTP client.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An auth server with a `connect/token` endpoint (for example, Duende IdentityServer)
- A client ID and secret for that server

## Settings

The app reads the `Authentication` section of `TokenConsoleApp/appsettings.json`:

| Setting        | Required | What it is                      |
| -------------- | -------- | ------------------------------- |
| `Authority`    | Yes      | Base URL of the auth server     |
| `ClientId`     | Yes      | Your client ID                  |
| `ClientSecret` | Yes      | Your client secret              |
| `ApiName`      | No       | Not used by the app yet         |
| `AccessScope`  | No       | Not sent in the token request   |

Environment variables override the file. Use them to keep your secret out of git:

```bash
export Authentication__Authority="https://auth.example.com"
export Authentication__ClientId="my-client"
export Authentication__ClientSecret="my-secret"
```

In PowerShell, use `$env:Authentication__ClientSecret="my-secret"`.

## Run

`appsettings.json` is read from the current folder, so run the app from the project folder:

```bash
cd TokenConsoleApp
dotnet run
```

You should see something like this:

```text
Getting token from AuthService
Accessing: https://auth.example.com
Access token: eyJhbGciOi...
Expires In: 3600 seconds
TokenType: Bearer
Scope: api1
```

If the server rejects the request, the app prints the status code and response body, then exits with an error.

## Project layout

| File                 | What it does                               |
| -------------------- | ------------------------------------------ |
| `Program.cs`         | Loads settings and requests the token      |
| `IAuthApi.cs`        | Refit interface for the token endpoint     |
| `TokenRequest.cs`    | Form fields sent to the server             |
| `TokenResponse.cs`   | Token returned by the server               |
| `AuthJsonContext.cs` | JSON setup generated at build time         |
| `AuthSettings.cs`    | Settings from the `Authentication` section |
