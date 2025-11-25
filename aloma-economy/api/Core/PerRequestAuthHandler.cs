using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace aloma_economy.api.Core;

public class PerRequestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IApiAuthenticator authenticator)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    private const string SchemeName = "CustomCookieAuth";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var cookieValue = Request.Cookies["AuthCookie"];

        if (string.IsNullOrWhiteSpace(cookieValue))
            return AuthenticateResult.Fail("No auth cookie");

        var result = await authenticator.AuthenticateFromCookie(cookieValue);
        if (!result.Successful)
            return AuthenticateResult.Fail("Invalid cookie");

        var ticket = new AuthenticationTicket(result.Principal, SchemeName);
        return AuthenticateResult.Success(ticket);
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}