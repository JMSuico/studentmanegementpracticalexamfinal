using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace StudentManagementSystem.Features.Helpers;

/// <summary>
/// Custom authentication state provider that manages login/logout state in-memory.
/// </summary>
public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_currentUser));
    }

    public void MarkUserAsAuthenticated(int userId, string username, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(claims, "CustomAuth");
        _currentUser = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void MarkUserAsLoggedOut()
    {
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public int GetCurrentUserId()
    {
        var claim = _currentUser.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    public string GetCurrentUserRole()
    {
        var claim = _currentUser.FindFirst(ClaimTypes.Role);
        return claim?.Value ?? string.Empty;
    }

    public string GetCurrentUsername()
    {
        var claim = _currentUser.FindFirst(ClaimTypes.Name);
        return claim?.Value ?? string.Empty;
    }
}
