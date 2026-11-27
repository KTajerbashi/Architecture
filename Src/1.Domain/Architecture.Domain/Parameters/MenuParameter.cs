using Architecture.SharedKernel.Enums;

namespace Architecture.Domain.Parameters;

public static class MenuParameter
{
    public record Create(
        string Title,
        string TitleEn,
        string Icon,
        string Path,
        int? ParentId,
        int OrderNo,
        MenuLevelEnum MenuType);
}
