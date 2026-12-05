namespace Architecture.SharedKernel.Models;

public interface IDropDown<TId>
{
    public TId Id { get; }
}
public abstract class DropDown<TId> : IDropDown<TId>
{
    public TId Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
