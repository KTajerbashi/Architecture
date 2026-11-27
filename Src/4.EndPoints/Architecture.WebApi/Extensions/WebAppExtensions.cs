using System.Security.Claims;
using Architecture.SharedKernel;

namespace Architecture.WebApi.Extensions;

public static class WebAppExtensions
{
    public static ProviderService GetProviderServices(this HttpContext context)
    {
        return (ProviderService)context?.RequestServices.GetService(typeof(ProviderService));
    }
    public static string GetClaim(this ClaimsPrincipal userClaimsPrincipal, string claimType)
    {
        return userClaimsPrincipal.Claims?.FirstOrDefault((Claim x) => x.Type == claimType)?.Value;
    }
    public static string GetSession(this HttpContext context, string sessionKey)
    {
        return context.Session.GetString(sessionKey);
    }
    public static string GetClaim(this HttpContext context, string claimType)
    {
        return context.User.GetClaim(claimType);
    }

    public static string GetClaim(this IHttpContextAccessor context, string claimType)
    {
        return context.HttpContext?.User.GetClaim(claimType);
    }
}
