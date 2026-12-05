namespace Architecture.SharedKernel.Models;

public interface ITreeViewModel
{

}
public abstract class TreeViewModel<T> : ITreeViewModel
{
    public int ID { get; set; }
    public Guid Guid { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public List<T> Children { get; set; } = [];
}
