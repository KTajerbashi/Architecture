namespace Architecture.Infrastructure.Persistence.Configuration;

public static class ModelBuilderExtensions
{
    public static class ShadowPropertyNames
    {
        public const string CreatedByUserRoleId = "CreatedByUserRoleId";
        public const string CreatedDate = "CreatedDate";

        public const string UpdatedByUserRoleId = "UpdatedByUserRoleId";
        public const string UpdatedDate = "UpdatedDate";

        public const string IsActive = "IsActive";
        public const string IsDeleted = "IsDeleted";
    }

    public static EntityTypeBuilder<TEntity> ConfigureShadowProperties<TEntity>(
        this EntityTypeBuilder<TEntity> builder)
        where TEntity : class
    {
        ConfigureShadowProperties((EntityTypeBuilder)builder);

        return builder;
    }

    public static ModelBuilder ConfigureShadowProperties(
        this ModelBuilder builder)
    {
        var entityTypes = builder.Model.GetEntityTypes()
            .Where(x =>
                x.ClrType != null &&
                x.BaseType == null &&
                !x.IsOwned() &&
                !x.HasSharedClrType &&
                x.FindPrimaryKey() != null)
            .ToList();

        foreach (var entityType in entityTypes)
        {
            ConfigureShadowProperties(
                builder.Entity(entityType.ClrType));
        }

        return builder;
    }

    private static void ConfigureShadowProperties(
        EntityTypeBuilder builder)
    {
        builder.Property<int>(ShadowPropertyNames.CreatedByUserRoleId)
            .IsRequired();

        builder.Property<DateTime>(ShadowPropertyNames.CreatedDate)
            .IsRequired();

        builder.Property<int?>(ShadowPropertyNames.UpdatedByUserRoleId)
            .IsRequired(false);

        builder.Property<DateTime?>(ShadowPropertyNames.UpdatedDate)
            .IsRequired(false);

        builder.Property<bool>(ShadowPropertyNames.IsActive)
            .IsRequired();

        builder.Property<bool>(ShadowPropertyNames.IsDeleted)
            .IsRequired();
    }
}
