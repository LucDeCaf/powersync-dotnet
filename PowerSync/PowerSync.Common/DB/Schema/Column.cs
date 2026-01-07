namespace PowerSync.Common.DB.Schema;

using Newtonsoft.Json;

public enum ColumnType
{
    TEXT,
    INTEGER,
    REAL
}

public class ColumnOptions(string Name, ColumnType? Type)
{
    public string Name { get; set; } = Name;
    public ColumnType? Type { get; set; } = Type;
}

public class Column(ColumnOptions options)
{
    public const int MAX_AMOUNT_OF_COLUMNS = 1999;

    public string Name { get; set; } = options.Name;

    public ColumnType Type { get; set; } = options.Type ?? ColumnType.TEXT;

    public static ColumnType ConvertType(Type type)
    {
        if (type == typeof(string)) return ColumnType.TEXT;
        if (type == typeof(int) || type == typeof(bool)) return ColumnType.INTEGER;
        if (type == typeof(double) || type == typeof(float)) return ColumnType.REAL;

        throw new ArgumentException($"Unsupported type: {type.Name}");
    }

    public string ToJSON()
    {
        return JsonConvert.SerializeObject(new
        {
            name = Name,
            type = Type.ToString()
        });
    }
}

