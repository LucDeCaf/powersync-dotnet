namespace PowerSync.Common.Tests.DB.Schema;

using Newtonsoft.Json;

using PowerSync.Common.Client;
using PowerSync.Common.DB.Crud;
using PowerSync.Common.DB.Schema;
using PowerSync.Common.DB.Schema.Attributes;

[Table("logs")]
public class Log
{
    [PrimaryKey]
    public string LogId { get; set; }

    [Column("level")]
    public string LogLevel { get; set; }

    [Column("content")]
    public string Content { get; set; }
}

public class CustomSchema
{
    public static Table Logs = TableBuilder
        .FromType(typeof(Log))
        .Build();

    public static Schema PowerSyncSchema = new() { Logs };
}

public class SchemaTests
{
    [Fact]
    public async Task NewSchemaSyntaxTest()
    {
        var uniqueDbName = $"test-{Guid.NewGuid()}.db";

        var db = new PowerSyncDatabase(new PowerSyncDatabaseOptions
        {
            Database = new SQLOpenOptions { DbFilename = uniqueDbName },
            Schema = CustomSchema.PowerSyncSchema,
        });

        await db.Init();

        var initialCrudRows = await db.GetAll<object>("SELECT * FROM ps_crud");
        Assert.Empty(initialCrudRows);

        var testId = Guid.NewGuid().ToString();
        await db.Execute("INSERT INTO logs(id, level, content) VALUES(?, ?, ?)", [testId, "INFO", "test log"]);
        var crudEntry = await db.Get<CrudEntryJSON>("SELECT data FROM ps_crud ORDER BY id");
        Assert.Equal(
            JsonConvert.SerializeObject(new
            {
                op = "PUT",
                id = testId,
                type = "logs",
                data = new { content = "test log", level = "INFO" }
            }),
            crudEntry.Data
        );

        var logRows = await db.GetAll<Log>("SELECT * FROM logs");
        Assert.Equal(1, logRows.Length);

        var log = logRows.First()!;
        Assert.Equal(testId, log.LogId);
        Assert.Equal("test log", log.Content);
        Assert.Equal("INFO", log.LogLevel);

        await db.Close();
    }
}
