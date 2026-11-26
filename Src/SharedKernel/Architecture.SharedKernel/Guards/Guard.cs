using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Architecture.SharedKernel.Guards;

/// <summary>
/// Guards against programmer errors (throws). Expected business failures must use Result instead.
/// </summary>
public static class Guard
{
    public static T NotNull<T>(
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        return value;
    }

    public static string NotNullOrWhiteSpace(
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be null, empty or whitespace.", paramName);
        }


        return value;
    }

    public static T NotDefault<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (EqualityComparer<T>.Default.Equals(value, default!))
        {
            throw new ArgumentException("Value cannot be the default value.", paramName);
        }

        return value;
    }
}
