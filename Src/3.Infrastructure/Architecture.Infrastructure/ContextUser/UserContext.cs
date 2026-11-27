using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Architecture.Infrastructure.ContextUser;

public sealed class UserContext(
    IHttpContextAccessor httpContextAccessor)
    : IUser, IScopeLifetime
{
    private HttpContext? HttpContext =>
        httpContextAccessor.HttpContext;

    private ClaimsPrincipal? Principal =>
        HttpContext?.User;

    public bool IsAuthenticated =>
        Principal?.Identity?.IsAuthenticated == true;

    // User Identity

    public Guid? UserId =>
        GetGuidClaim(ClaimTypes.NameIdentifier);

    public Guid? UserRoleId =>
        GetGuidClaim(UserClaimTypes.UserRoleId);

    public Guid? RoleId =>
        GetGuidClaim(UserClaimTypes.RoleId);

    // Role Information

    public string RoleTitle =>
        GetClaim(UserClaimTypes.RoleTitle)
        ?? GetClaim(ClaimTypes.Role)
        ?? string.Empty;

    // Personal Information

    public string DisplayName =>
        GetClaim(UserClaimTypes.DisplayName)
        ?? GetClaim(ClaimTypes.Name)
        ?? BuildDisplayName()
        ?? string.Empty;

    public string Email =>
        GetClaim(ClaimTypes.Email)
        ?? string.Empty;

    // HTTP Request Information

    public string UserAgent =>
        HttpContext?.Request.Headers.UserAgent.ToString()
        ?? string.Empty;

    public string ClientIp =>
        HttpContext?.Connection.RemoteIpAddress?
            .MapToIPv4()
            .ToString()
        ?? string.Empty;

    // Authorization Information

    public bool IsAdmin =>
        bool.TryParse(
            GetClaim(UserClaimTypes.IsAdmin),
            out var isAdmin) && isAdmin;

    // Private Methods

    private string? GetClaim(string claimType)
    {
        if (!IsAuthenticated)
            return null;

        return Principal?.FindFirst(claimType)?.Value;
    }

    private Guid? GetGuidClaim(string claimType)
    {
        var value = GetClaim(claimType);

        return Guid.TryParse(value, out var id)
            ? id
            : null;
    }

    private string? BuildDisplayName()
    {
        var firstName = GetClaim(ClaimTypes.GivenName);
        var lastName = GetClaim(ClaimTypes.Surname);

        var displayName = string.Join(
            " ",
            new[] { firstName, lastName }
                .Where(value =>
                    !string.IsNullOrWhiteSpace(value)));

        return string.IsNullOrWhiteSpace(displayName)
            ? null
            : displayName;
    }
}
