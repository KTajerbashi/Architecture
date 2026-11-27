using System.ComponentModel;

namespace Architecture.SharedKernel.Enums;
public enum PrivilegeEnum : byte
{
    [Description("")]
    ModuleSchema = 0,

    [Description("")]
    Menu = 1,

    [Description("")]
    Create = 2,

    [Description("")]
    Update = 3,

    [Description("")]
    Delete = 4,

    [Description("")]
    Read = 5,

    [Description("")]
    Custom = 6,
}
