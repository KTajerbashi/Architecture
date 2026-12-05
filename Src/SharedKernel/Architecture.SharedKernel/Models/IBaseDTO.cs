namespace Architecture.SharedKernel.Models;

public interface IBaseDTO
{

}
public abstract class BaseDTO : IBaseDTO
{
    public Guid EntityId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
