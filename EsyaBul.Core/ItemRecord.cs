namespace EsyaBul.Core;

public enum RecordKind { Lost, Found }
public enum RecordStatus { Open, Closed }

public sealed record Category(long Id, string Name);

public sealed record ItemRecord
{
    public long Id { get; init; }
    public long CategoryId { get; init; }
    public string CategoryName { get; init; } = "";
    public RecordKind Kind { get; init; }
    public RecordStatus Status { get; init; }
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public string Location { get; init; } = "";
    public DateOnly EventDate { get; init; }
}

public interface IItemRepository
{
    IReadOnlyList<Category> ListCategories();
    IReadOnlyList<ItemRecord> List();
    long Save(ItemRecord record);
    void Delete(long id);
}
