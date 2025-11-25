namespace aloma_economy.api.Core;

using System.Security.Claims;
using System.Threading.Tasks;
using aloma_economy.Features.Auth;

public interface IApiAuthenticator
{
    Task<AuthFromCookieResult> AuthenticateFromCookie(string cookieValue);
}

public class ApiAuthenticator : IApiAuthenticator
{
    private readonly ITokenService _tokenService;

    public ApiAuthenticator(ITokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public Task<AuthFromCookieResult> AuthenticateFromCookie(string cookieValue)
    {
        var principal = _tokenService.ValidateToken(cookieValue);
        
        if (principal != null)
        {
            return Task.FromResult(new AuthFromCookieResult
            {
                Successful = true,
                Principal = principal
            });
        }

        return Task.FromResult(new AuthFromCookieResult { Successful = false });
    }
}

public class AuthFromCookieResult
{
    public bool Successful { get; set; }
    public ClaimsPrincipal Principal { get; set; }
    public bool ShouldPurgeCookie { get; set; }
}