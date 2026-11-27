namespace Architecture.Domain.Aggregates.Setting;

// Settings Table
[Table("Settings", Schema = "Setting")]
public class SettingEntity : AggregateRoot<int>
{
    public string Name { get; private set; }
    public string Value { get; private set; }
    public string Category { get; private set; }
    public Description Description { get; private set; }
    public bool IsEncrypted { get; private set; }
    private SettingEntity()
    {

    }

    public static SettingEntity Create(string name, string category, string description, string value)
    {
        return new SettingEntity() { Name = name, Category = category, Description = description, Value = value, IsEncrypted = false };
    }

    public void SetValue(string encryptedValue, bool isEncrypted = true)
    {
        Value = encryptedValue;
        IsEncrypted = isEncrypted;
    }

    public void Update(string name, string category, string description, string value)
    {
        Name = name;
        Category = category;
        Description = description;
        Value = value;
        IsEncrypted = false;
    }

    #region Properties
    #endregion
    #region Constructor
    #endregion
    #region Methods
    #endregion
    #region Relations
    #endregion
}
