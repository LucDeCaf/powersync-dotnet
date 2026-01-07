namespace PowerSync.Common.DB.Schema;

using System.Collections;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class Schema : IEnumerable
{
    private Dictionary<string, Table> Tables;

    public Schema()
    {
        Tables = new();
    }

    public Schema(Dictionary<string, Table> tables)
    {
        Tables = tables;
    }

    public void Add(Table table)
    {
        Tables[table.Name] = table;
    }

    public void Validate()
    {
        foreach (var kvp in Tables)
        {
            var tableName = kvp.Key;
            var table = kvp.Value;

            if (Table.InvalidSQLCharacters.IsMatch(tableName))
            {
                throw new Exception($"Invalid characters in table name: {tableName}");
            }

            table.Validate();
        }
    }

    public string ToJSON()
    {
        var jsonObject = new
        {
            tables = Tables.Select(kv =>
            {
                var json = JObject.Parse(kv.Value.ToJSON(kv.Key));
                var orderedJson = new JObject { ["name"] = kv.Key };
                orderedJson.Merge(json, new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Concat });
                return orderedJson;
            }).ToList()
        };

        return JsonConvert.SerializeObject(jsonObject);
    }

    public IEnumerator GetEnumerator() => Tables.GetEnumerator();
}
