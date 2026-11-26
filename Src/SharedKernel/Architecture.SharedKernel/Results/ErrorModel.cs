namespace Architecture.SharedKernel.Results;

public sealed record ErrorModel(string Code, string Description, ErrorType Type)
{
    public static readonly ErrorModel None = new(string.Empty, string.Empty, ErrorType.Failure);

    public static readonly ErrorModel NullValue =
        new("General.NullValue", "A null value was provided.", ErrorType.Failure);

    public static ErrorModel Failure(string code, string description) =>
        new(code, description, ErrorType.Failure);

    public static ErrorModel Validation(string code, string description) =>
        new(code, description, ErrorType.Validation);

    public static ErrorModel NotFound(string code, string description) =>
        new(code, description, ErrorType.NotFound);

    public static ErrorModel Conflict(string code, string description) =>
        new(code, description, ErrorType.Conflict);

    public static ErrorModel Unauthorized(string code, string description) =>
        new(code, description, ErrorType.Unauthorized);

    public static ErrorModel Forbidden(string code, string description) =>
        new(code, description, ErrorType.Forbidden);
}
