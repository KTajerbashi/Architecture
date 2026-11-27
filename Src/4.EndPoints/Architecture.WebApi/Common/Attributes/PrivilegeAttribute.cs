namespace Architecture.WebApi.Common.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public sealed class PrivilegeAttribute : Attribute
{
    public string Schema { get; }
    public string Name { get; }
    public string Title { get; }
    public PrivilegeEnum? RequiredPrivilege { get; }

    // برای Controller: نام ماژول یا منبع
    public PrivilegeAttribute(string schema, string name, string title)
    {
        Name = name;
        Title = title;
        Schema = schema;
        RequiredPrivilege = PrivilegeEnum.ModuleSchema;
    }

    // برای Action: نام عملیات و نوع مجوز
    public PrivilegeAttribute(string name, PrivilegeEnum requiredPrivilege, string title = "")
    {
        Name = name;
        Title = string.IsNullOrWhiteSpace(title) ? requiredPrivilege.GetEnumDescription() : title;
        RequiredPrivilege = requiredPrivilege;
    }
}
