using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using System.Globalization;

namespace ApiGateway.Middleware;

public static class TokenHandler
{
    public static void HandleToken(TokenValidatedContext context)
    {
        var response = context.TokenEndpointResponse
            ?? throw new InvalidOperationException("The identity server did not return a token response.");
        if (string.IsNullOrWhiteSpace(response.AccessToken) || string.IsNullOrWhiteSpace(response.IdToken) ||
            !int.TryParse(response.ExpiresIn, NumberStyles.None, CultureInfo.InvariantCulture, out var expiresIn) ||
            expiresIn <= 0)
            throw new InvalidOperationException("The identity server returned an incomplete token response.");

        var session = context.HttpContext.Session;
        session.SetString(SessionKeys.AccessToken, response.AccessToken);
        session.SetString(SessionKeys.IdToken, response.IdToken);
        // A refresh token is optional, even when offline access was requested.
        if (string.IsNullOrWhiteSpace(response.RefreshToken))
            session.Remove(SessionKeys.RefreshToken);
        else
            session.SetString(SessionKeys.RefreshToken, response.RefreshToken);
        session.SetString(SessionKeys.ExpiresAt, DateTimeOffset.UtcNow.AddSeconds(expiresIn)
            .ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
    }
}
