namespace CommandLine;

using PowerSync.Common.DB.Schema;
using PowerSync.Common.DB.Schema.Attributes;

[Table("todos")]
public class Todo(
    string id,
    string listId,
    string createdAt,
    string completedAt,
    string description,
    string createdBy,
    string completedBy,
    bool completed
)
{
    [PrimaryKey]
    string id = id;

    [Column("list_id")]
    [Indexed("list_idx")]
    string ListId = listId;

    [Column("created_at")]
    string CreatedAt = createdAt;

    [Column("completed_at")]
    string CompletedAt = completedAt;

    [Column("description")]
    string Description = description;

    [Column("created_by")]
    string CreatedBy = createdBy;

    [Column("completed_by")]
    string CompletedBy = completedBy;

    [Column("completed")]
    bool Completed = completed;
}

[Table("lists")]
class List(
    string id,
    string createdAt,
    string name,
    string ownerId
)
{
    [PrimaryKey]
    string id = id;

    [Column("created_at")]
    string CreatedAt = createdAt;

    [Column("name")]
    string Name = name;

    [Column("owner_id")]
    [Indexed("owner_idx")]
    string OwnerId = ownerId;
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
