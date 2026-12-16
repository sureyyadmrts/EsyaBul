namespace EsyaBul.Core;

public sealed class ItemService(IItemRepository repository)
{
    public IReadOnlyList<Category> ListCategories() => repository.ListCategories();

    public IReadOnlyList<ItemRecord> List() => repository.List();

    public long Save(ItemRecord record)
    {
        var normalized = record with
        {
            Title = record.Title.Trim(),
            Description = record.Description.Trim(),
            Location = record.Location.Trim()
        };

        if (normalized.Title.Length is < 3 or > 100)
            throw new ArgumentException("Eşya adı 3–100 karakter arasında olmalı.");

        if (normalized.Description.Length is < 5 or > 500)
            throw new ArgumentException("Açıklama 5–500 karakter arasında olmalı.");

        if (normalized.Location.Length is < 2 or > 100)
            throw new ArgumentException("Yer bilgisi 2–100 karakter arasında olmalı.");

        if (normalized.EventDate == default || normalized.EventDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Bugün veya daha önceki geçerli bir tarih seç.");

        if (!Enum.IsDefined(normalized.Kind) || !Enum.IsDefined(normalized.Status))
            throw new ArgumentException("Kayıt türünü ve durumunu seç.");

        if (!repository.ListCategories().Any(category => category.Id == normalized.CategoryId))
            throw new ArgumentException("Bir kategori seç.");

        return repository.Save(normalized);
    }

    public void Delete(long id) => repository.Delete(id);
}
