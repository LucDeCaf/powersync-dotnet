namespace PowerSync.Common.DB.Schema.Attributes;

using System.Reflection;

public class TableBuilder
{
    private string Name = "";
    private Dictionary<string, ColumnType> Columns = new();
    private TableOptions Options = new();

    public static TableBuilder FromType(Type type, TableOptions? options = null)
    {
        var metadata = type.GetCustomAttribute<TableAttribute>();
        if (metadata == null)
        {
            throw new Exception("Tables must be marked with the Table attribute.");
        }

        var parsedColumns = ParseProperties(type);
        var parsedOptions = options ?? new TableOptions();

        TableBuilder builder = new();

        builder.Name = metadata.Name;
        builder.Columns = parsedColumns;
        builder.Options = parsedOptions;

        return builder;
    }

    public TableBuilder SetLocalOnly(bool v)
    {
        this.Options.LocalOnly = v;
        return this;
    }

    public TableBuilder SetInsertOnly(bool v)
    {
        this.Options.InsertOnly = v;
        return this;
    }

    public TableBuilder SetViewName(string? v)
    {
        this.Options.ViewName = v;
        return this;
    }

    public TableBuilder SetTrackMetadata(bool v)
    {
        this.Options.TrackMetadata = v;
        return this;
    }

    public TableBuilder SetTrackPreviousValues(TrackPreviousOptions? options)
    {
        this.Options.TrackPreviousValues = options;
        return this;
    }

    public TableBuilder SetIgnoreEmptyUpdates(bool v)
    {
        this.Options.IgnoreEmptyUpdates = v;
        return this;
    }

    private static Dictionary<string, ColumnType> ParseProperties(Type type)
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

    public Table Build()
    {
        return new Table(Columns, Options);
    }
}

