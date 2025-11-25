using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace aloma_economy.Extensions;

public static class ControllerExtensions
{
    public static string? GetUserId(this ControllerBase controller)
    {
        return controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
    
    public static string? GetUsername(this ControllerBase controller)
    {
        return controller.User.Identity?.Name;
    }
    
    public static string? GetUserEmail(this ControllerBase controller)
    {
        return controller.User.FindFirst(ClaimTypes.Email)?.Value;
    }
}

