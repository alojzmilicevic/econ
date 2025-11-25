using Microsoft.AspNetCore.Authorization;
using aloma_economy.Features.Auth;

namespace aloma_economy.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userService.ValidateUserAsync(request.Username, request.Password);
        
        if (user == null)
            return Unauthorized(new { message = "Invalid username or password" });

        // Update last login time
        await _userService.UpdateLastLoginAsync(user.UserId);

        var token = _tokenService.GenerateToken(user);
        
        Response.Cookies.Append("AuthCookie", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddHours(8)
        });

        return Ok(new { 
            message = "Logged in successfully",
            username = user.Username
        });
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // Check if user already exists
        var existing = await _userService.GetUserByUsernameAsync(request.Username);
        if (existing != null)
            return BadRequest(new { message = "Username already taken" });

        var user = await _userService.CreateUserAsync(
            request.Username, 
            request.Password, 
            request.Email
        );

        return Ok(new { 
            message = "User created successfully", 
            userId = user.UserId,
            username = user.Username
        });
    }
    
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("AuthCookie", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        return Ok(new { message = "Logged out successfully" });
    }

    public record LoginRequest(string Username, string Password);
    public record RegisterRequest(string Username, string Password, string Email);
}
