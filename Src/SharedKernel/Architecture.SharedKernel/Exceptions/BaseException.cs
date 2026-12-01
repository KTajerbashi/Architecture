namespace Architecture.SharedKernel.Exceptions;

public abstract class BaseException : Exception
{
    protected BaseException()
    {
    }

    protected BaseException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
    protected BaseException(string msg) : base(msg) { }
    protected BaseException(string msg, params string[] parameters) : base(string.Format(msg, parameters))
    {
        Parameters = parameters;
    }
    protected BaseException(Exception exception) : base($"{exception.Message} - {exception.InnerException?.Message}") { }


    /// <summary>
    /// لیست پارامتر‌های خطا
    /// در صورتی که پارامتری وجود داشته باشد message را به صورت الگو ارسال کرده و مقادیر پارامتر‌ها در محل مخصوص در الگو قرار می‌گیرند.
    /// </summary>
    public string[] Parameters { get; set; } = [];
    public override string ToString()
    {
        if (Parameters?.Length < 1)
        {
            return Message;
        }


        string result = Message;

        for (int i = 0; i < Parameters?.Length; i++)
        {
            string placeHolder = $"{{{i}}}";
            result = result.Replace(placeHolder, Parameters[i]);
        }

        return result;
    }
}
