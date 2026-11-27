using Architecture.SharedKernel.Exceptions;

namespace Architecture.Domain.Exceptions;

public class ValueObjectStateException : BaseException
{
    public ValueObjectStateException(string message, params string[] parameters) : base(message, parameters)
    {
    }
}
