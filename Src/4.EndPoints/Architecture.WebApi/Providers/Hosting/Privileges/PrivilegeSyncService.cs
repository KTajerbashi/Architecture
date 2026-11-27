using Architecture.Application.Patterns.UnitOfWork;
using Architecture.Application.UseCases.Security.Privilege.Abstractions;
using Architecture.Domain.Aggregates.Security;
using Architecture.SharedKernel.ScrutorDI;

namespace Architecture.WebApi.Providers.Hosting.Privileges;

public sealed class PrivilegeSyncService : IScopeLifetime
{
    private readonly ILogger<PrivilegeSyncService> _logger;
    private readonly IPrivilegeScanner _scanner;
    private readonly IPrivilegeRepository _privilegeRepository;
    private readonly IUnitOfWork _unitOfWork;               // or your IUnitOfWork / repository

    public PrivilegeSyncService(
        ILogger<PrivilegeSyncService> logger,
        IPrivilegeScanner scanner,
        IPrivilegeRepository privilegeRepository,
        IUnitOfWork unitOfWork)
    {
        _scanner = scanner;
        _logger = logger;
        _privilegeRepository = privilegeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task SyncAsync(CancellationToken ct)
    {
        var descriptors = _scanner.Scan();

        // add .IgnoreQueryFilters() if BaseAuditableEntity uses soft-delete filters
        var existing = await _privilegeRepository.ToDictionaryAsync(ct);

        int added = 0, updated = 0;

        foreach (var level in descriptors.GroupBy(d => d.Level).OrderBy(g => g.Key))
        {
            foreach (var d in level)
            {
                if (!existing.TryGetValue(d.Command, out var entity))
                {
                    entity = PrivilegeEntity.Create(d.Command, d.Title, d.Type, d.Order);
                    await _privilegeRepository.AddAsync(entity, ct);
                    existing[d.Command] = entity;
                    added++;
                }
                else if (entity.Title != d.Title || entity.Type != d.Type)
                {
                    entity.UpdateDetails(d.Title, d.Type, d.Order);
                    updated++;
                }

                if (d.ParentCommand is not null)
                {
                    var parentId = existing[d.ParentCommand].Id;   // saved in the previous level
                    if (entity.ParentId != parentId)
                        entity.SetParent(parentId);
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);   // parents get their Ids before the next level
        }

        var orphaned = existing.Keys
            .Except(descriptors.Select(d => d.Command), StringComparer.OrdinalIgnoreCase)
            .ToList();

        _logger.LogInformation(
            "Privilege sync finished. Added: {Added}, Updated: {Updated}, Not in code anymore: {Orphaned}",
            added, updated, orphaned.Count);

        if (orphaned.Count > 0)
            _logger.LogWarning("Privileges no longer in code: {Commands}", string.Join(", ", orphaned));
    }
}
