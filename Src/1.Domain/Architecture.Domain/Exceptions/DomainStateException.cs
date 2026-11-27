using Architecture.SharedKernel.Exceptions;

namespace Architecture.Domain.Exceptions;

public class DomainStateException : BaseException
{
    public DomainStateException(string message, params string[] parameters) : base(message, parameters)
    {
    }

    public static DomainStateException Throw(string message, params string[] parameters) => new DomainStateException(message, parameters);
    public static DomainStateException Throw(string message) => new DomainStateException(message, null);
}
