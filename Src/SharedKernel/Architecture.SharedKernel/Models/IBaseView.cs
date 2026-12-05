namespace Architecture.SharedKernel.Models;

public interface IBaseView
{

}
public abstract class BaseView : IBaseView
{
    public Guid EntityId { get; set; }
}
