using System.ComponentModel;

namespace Architecture.SharedKernel.Enums;

public enum MenuLevelEnum : byte
{
    [Description("مسیر")]
    Link = 1,

    [Description("شاخص")]
    Sub = 2,

}
