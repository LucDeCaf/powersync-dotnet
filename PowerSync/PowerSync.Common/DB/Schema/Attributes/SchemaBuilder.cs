namespace PowerSync.Common.DB.Schema.Attributes;

/// <summary>
/// Builds a PowerSync Schema using attributes defined on classes/structs
/// </summary>
public class SchemaBuilder
{
    private Dictionary<string, Table> tables = new();

    public SchemaBuilder AddTable(Type type, TableOptions? options = null)
    {
        var table = TableBuilder.FromType(type, options).Build();
        tables.Add(table.Name, table);
        return this;
    }

    public Schema Build()
    {
        return new Schema(tables);
    }
}
