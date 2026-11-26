namespace Architecture.SharedKernel.Time;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
