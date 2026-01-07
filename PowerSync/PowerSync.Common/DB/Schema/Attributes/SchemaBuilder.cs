namespace PowerSync.Common.DB.Schema.Attributes;

using System.Reflection;

/// <summary>
/// Builds a PowerSync Schema using attributes defined on classes/structs
/// </summary>
public class SchemaBuilder
{
    private Dictionary<string, Table> tables = new();

    public SchemaBuilder AddTable(Type type, TableOptions? options = null)
    {
        var metadata = type.GetCustomAttribute<TableAttribute>();
        if (metadata == null)
        {
            throw new Exception("Tables must be marked with the TableAttribute attribute.");
        }

        var parsedColumns = ParseProperties(type);
        var parsedOptions = options ?? new TableOptions();

        Table table = new(
            parsedColumns,
            parsedOptions
        );

        string tableName = metadata.Name;

        tables.Add(tableName, table);

        return this;
    }

    private Dictionary<string, ColumnType> ParseProperties(Type type)
    {
        var parsedColumns = new Dictionary<string, ColumnType>();
        var properties = type.GetProperties();

        bool foundPrimaryKey = false;
        foreach (var prop in properties)
        {
            var isPrimaryKey = prop.GetCustomAttribute<PrimaryKeyAttribute>() != null;
            if (isPrimaryKey)
            {
                if (foundPrimaryKey)
                {
                    throw new Exception("Multiple primary keys found.");
                }
                foundPrimaryKey = true;
                parsedColumns.Add("id", ColumnType.TEXT);
                continue;
            }

            var columnAttr = prop.GetCustomAttribute<ColumnAttribute>();
            if (columnAttr == null) continue;

            string internalFieldName = columnAttr.InternalFieldName;
            // TODO figure out what field names need to be restricted
            if (internalFieldName == "id" || internalFieldName == "_id")
            {
                throw new Exception("Cannot manually specify 'id' field, use PrimaryKey attribute instead.");
            }

            if (parsedColumns.ContainsKey(internalFieldName))
            {
                throw new Exception("Duplicate column names.");
            }

            ColumnType columnType = Column.ConvertType(prop.PropertyType);

            parsedColumns.Add(internalFieldName, columnType);
        }

        if (!foundPrimaryKey)
        {
            throw new Exception("Missing primary key.");
        }

        return parsedColumns;
    }

    public Schema Build()
    {
        return new Schema(tables);
    }
}
