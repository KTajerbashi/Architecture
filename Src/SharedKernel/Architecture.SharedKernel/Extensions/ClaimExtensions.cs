using System.ComponentModel;
using System.Security.Claims;

namespace Architecture.SharedKernel.Extensions;

public static class ClaimExtensions
{
    /// <summary>
    /// Returns the first claim value for the given type, or null if not present.
    /// </summary>
    public static string? GetClaimValue(this ClaimsPrincipal principal, string claimType)
    {
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentException.ThrowIfNullOrWhiteSpace(claimType);

        return principal.FindFirst(claimType)?.Value;
    }

    /// <summary>
    /// Returns the first claim value for the given type, throwing if missing.
    /// </summary>
    public static string GetRequiredClaimValue(this ClaimsPrincipal principal, string claimType)
    {
        return principal.GetClaimValue(claimType)
            ?? throw new InvalidOperationException($"Required claim '{claimType}' was not found.");
    }

    /// <summary>
    /// Returns all values for the given claim type.
    /// </summary>
    public static IEnumerable<string> GetClaimValues(this ClaimsPrincipal principal, string claimType)
    {
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentException.ThrowIfNullOrWhiteSpace(claimType);

        return principal.FindAll(claimType).Select(c => c.Value);
    }

    /// <summary>
    /// Returns a claim value converted to the target type, or default(T) if not present.
    /// </summary>
    public static T? GetClaimValue<T>(this ClaimsPrincipal principal, string claimType)
    {
        var value = principal.GetClaimValue(claimType);
        if (string.IsNullOrWhiteSpace(value))
            return default;

        var converter = TypeDescriptor.GetConverter(typeof(T));
        if (!converter.CanConvertFrom(typeof(string)))
            throw new InvalidOperationException($"Type '{typeof(T).Name}' cannot be converted from a claim string value.");

        return (T?)converter.ConvertFromInvariantString(value);
    }

    /// <summary>
    /// Returns the claim value converted to the target type, throwing if missing or unparsable.
    /// </summary>
    public static T GetRequiredClaimValue<T>(this ClaimsPrincipal principal, string claimType)
    {
        var value = principal.GetClaimValue(claimType)
            ?? throw new InvalidOperationException($"Required claim '{claimType}' was not found.");

        var converter = TypeDescriptor.GetConverter(typeof(T));
        if (!converter.CanConvertFrom(typeof(string)))
            throw new InvalidOperationException($"Type '{typeof(T).Name}' cannot be converted from a claim string value.");

        return (T?)converter.ConvertFromInvariantString(value)
            ?? throw new InvalidOperationException($"Claim '{claimType}' has value '{value}' which could not be converted to '{typeof(T).Name}'.");
    }

    /// <summary>
    /// Returns the user's subject identifier (sub / nameidentifier).
    /// </summary>
    public static string? GetSubjectId(this ClaimsPrincipal principal)
        => principal.GetClaimValue(ClaimTypes.NameIdentifier)
           ?? principal.GetClaimValue("sub");

    /// <summary>
    /// Checks whether the principal has a claim of the given type with the given value.
    /// </summary>
    public static bool HasClaim(this ClaimsPrincipal principal, string claimType, string claimValue)
    {
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentException.ThrowIfNullOrWhiteSpace(claimType);
        ArgumentNullException.ThrowIfNull(claimValue);

        return principal.HasClaim(c => c.Type == claimType && c.Value == claimValue);
    }

    /// <summary>
    /// Adds a claim to a ClaimsIdentity, skipping duplicates of the same type/value.
    /// </summary>
    public static void AddClaimIfMissing(this ClaimsIdentity identity, string claimType, string claimValue)
    {
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentException.ThrowIfNullOrWhiteSpace(claimType);

        if (!identity.HasClaim(claimType, claimValue))
            identity.AddClaim(new Claim(claimType, claimValue));
    }
}
