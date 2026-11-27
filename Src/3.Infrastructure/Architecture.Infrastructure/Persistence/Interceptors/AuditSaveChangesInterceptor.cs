using Architecture.Infrastructure.ContextUser;
using Architecture.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;

namespace Architecture.Infrastructure.Persistence.Interceptors;

public sealed class AuditSaveChangesInterceptor
    (IUser user, IOptions<SystemAuditOptions> options)
    : SaveChangesInterceptor
{
    private readonly IUser _user = user;
    private readonly SystemAuditOptions _options = options.Value;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData,InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,InterceptionResult<int> result,CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);

        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null) return;

        var entries = context.ChangeTracker
            .Entries()
            .Where(x =>
                x.State is
                        EntityState.Added
                    or  EntityState.Modified
                    or  EntityState.Deleted
                    )
            .Where(IsAuditable)
            .ToList();

        if (entries.Count == 0) return;

        var userRoleId = _user.UserRoleId
            ?? _options.SystemUserRoleId;

        if (_user.UserId.HasValue)
        {
            userRoleId = _user.UserRoleId
                ?? throw new InvalidOperationException("Authenticated user must have an active UserRole.");
        }
        else
        {
            userRoleId = _options.SystemUserRoleId;
        }

        if (userRoleId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "A valid UserRoleId is required for audit operations.");
        }

        var now = DateTime.Now;

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    SetCreatedAudit(entry, userRoleId, now);
                    break;

                case EntityState.Modified:
                    SetUpdatedAudit(entry, userRoleId, now);
                    break;

                case EntityState.Deleted:
                    SetSoftDelete(entry, userRoleId, now);
                    break;
            }
        }
    }

    private static bool IsAuditable(EntityEntry entry)
    {
        var metadata = entry.Metadata;

        return metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.CreatedByUserRoleId) != null
               && metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.CreatedDate) != null
               && metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.UpdatedByUserRoleId) != null
               && metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.UpdatedDate) != null
               && metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.IsActive) != null
               && metadata.FindProperty(
                   ModelBuilderExtensions.ShadowPropertyNames.IsDeleted) != null;
    }

    private static void SetCreatedAudit(
        EntityEntry entry,
        Guid userRoleId,
        DateTime now)
    {
        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedByUserRoleId)
            .CurrentValue = userRoleId;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedDate)
            .CurrentValue = now;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.IsActive)
            .CurrentValue = true;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.IsDeleted)
            .CurrentValue = false;
    }

    private static void SetUpdatedAudit(
        EntityEntry entry,
        Guid userRoleId,
        DateTime now)
    {
        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.UpdatedByUserRoleId)
            .CurrentValue = userRoleId;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.UpdatedDate)
            .CurrentValue = now;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedByUserRoleId)
            .IsModified = false;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedDate)
            .IsModified = false;
    }

    private static void SetSoftDelete(
        EntityEntry entry,
        Guid userRoleId,
        DateTime now)
    {
        entry.State = EntityState.Modified;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.IsDeleted)
            .CurrentValue = true;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.UpdatedByUserRoleId)
            .CurrentValue = userRoleId;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.UpdatedDate)
            .CurrentValue = now;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedByUserRoleId)
            .IsModified = false;

        entry.Property(
            ModelBuilderExtensions.ShadowPropertyNames.CreatedDate)
            .IsModified = false;
    }
}
