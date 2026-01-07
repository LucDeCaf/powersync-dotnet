namespace PowerSync.Common.DB.Schema.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class TableAttribute : Attribute
{
    public string Name { get; }

    public TableAttribute(string name)
    {
        Name = name;
    }
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class ColumnAttribute : Attribute
{
    public readonly string InternalFieldName;

    public ColumnAttribute(string internalFieldName)
    {
        InternalFieldName = internalFieldName;
    }
}

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class PrimaryKeyAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class IndexedAttribute : Attribute
{
    public readonly string Name;

    public IndexedAttribute(string name)
    {
        Name = name;
    }
}

