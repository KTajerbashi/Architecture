namespace Architecture.SharedKernel.Exceptions;

public class ValueObjectStateException : BaseException
{
    public ValueObjectStateException()
    {
    }

    public ValueObjectStateException(string msg, params string[] parameters) : base(msg, parameters)
    {
    }
}
