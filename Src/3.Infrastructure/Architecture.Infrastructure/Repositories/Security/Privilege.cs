using Architecture.Application.UseCases.Security.Privilege.Abstractions;
using Architecture.Domain.Aggregates.Security;
using Architecture.Infrastructure.Patterns.Repository;
using Architecture.Infrastructure.Persistence;

namespace Architecture.Infrastructure.Repositories.Security;

public class PrivilegeRepository : Repository<PrivilegeEntity, int>, IPrivilegeRepository
{
    public PrivilegeRepository(DatabaseContext context) : base(context)
    {
    }

    public Task<Dictionary<string, PrivilegeEntity>> ToDictionaryAsync(CancellationToken ct)
    {
        // add .IgnoreQueryFilters() if BaseAuditableEntity uses soft-delete filters
        return DbSet.ToDictionaryAsync(p => p.Command, StringComparer.OrdinalIgnoreCase, ct);

    }
}
