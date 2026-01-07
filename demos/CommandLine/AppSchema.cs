namespace CommandLine;

using PowerSync.Common.DB.Schema;
using PowerSync.Common.DB.Schema.Attributes;

[Table("todos")]
public class Todo
{
    [PrimaryKey]
    string TodoId;

    [Column("list_id")]
    [Indexed("list_idx")]
    string ListId;

    [Column("created_at")]
    string CreatedAt;

    [Column("completed_at")]
    string CompletedAt;

    [Column("description")]
    string Description;

    [Column("created_by")]
    string CreatedBy;

    [Column("completed_by")]
    string CompletedBy;

    [Column("completed")]
    bool Completed;
}

[Table("lists")]
public class List
{
    [PrimaryKey]
    string ListId;

    [Column("created_at")]
    string CreatedAt;

    [Column("name")]
    string Name;

    [Column("owner_id")]
    [Indexed("owner_idx")]
    string OwnerId;
}

class AppSchema
{
    public static Table Todos = TableBuilder
        .FromType(typeof(Todo))
        .SetLocalOnly(true)
        .SetInsertOnly(true)
        .Build();

    public static Table Lists = TableBuilder
        .FromType(typeof(List))
        .Build();

    public static Schema PowerSyncSchema = new() {
        Todos,
        Lists
    };
}
