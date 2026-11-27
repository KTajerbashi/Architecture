using Architecture.SharedKernel.Enums;

namespace Architecture.WebApi.Providers.Hosting.Privileges;

public sealed record PrivilegeDescriptor(
    string Command,
    string Title,
    PrivilegeEnum Type,
    int Order,
    int Level,
    string ParentCommand
    );
