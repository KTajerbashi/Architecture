using Architecture.Domain.Aggregates.Security;
using Architecture.SharedKernel.Repository;

namespace Architecture.Application.UseCases.Security.Privilege.Abstractions;

public interface IPrivilegeRepository : IRepository<PrivilegeEntity, int>
{
    Task<Dictionary<string, PrivilegeEntity>> ToDictionaryAsync(CancellationToken ct);
}
