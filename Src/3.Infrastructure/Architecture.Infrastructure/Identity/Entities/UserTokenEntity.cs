using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.Identity.Entities;

[Table("UserTokens", Schema = "Security")]
public class UserTokenEntity : IdentityUserToken<int>
{

    public UserTokenEntity()
    {

    }

    public EntityId EntityId { get; private set; } = EntityId.Generate();
    public int CreatedByUserRoleId { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public int? UpdatedByUserRoleId { get; private set; }
    public DateTime? UpdatedDate { get; private set; }

    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }

}
