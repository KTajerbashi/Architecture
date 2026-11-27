namespace Architecture.WebApi.Providers.Hosting.Privileges;

public interface IPrivilegeScanner
{
    IReadOnlyList<PrivilegeDescriptor> Scan();
}
