using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.ValueConversion;

public static class Extensions
{

    public static void AddConversionConfiguration(this ModelConfigurationBuilder modelConfiguration)
    {
        modelConfiguration.Properties<Title>().HaveConversion<TitleConversion>();
        modelConfiguration.Properties<Description>().HaveConversion<DescriptionConversion>();
        modelConfiguration.Properties<EntityId>().HaveConversion<EntityIdConversion>();
        //modelConfiguration.Properties<LegalNationalId>().HaveConversion<LegalNationalIdConversion>();
        //modelConfiguration.Properties<NationalCode>().HaveConversion<NationalCodeConversion>();
    }
}
