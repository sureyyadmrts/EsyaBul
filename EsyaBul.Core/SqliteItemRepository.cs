using System.Globalization;
using Microsoft.Data.Sqlite;

namespace EsyaBul.Core;

public sealed class SqliteItemRepository : IItemRepository
{
    private readonly string connectionString;

    public SqliteItemRepository(string databasePath)
    {
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true
        }.ToString();

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Items (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CategoryId INTEGER NOT NULL REFERENCES Categories(Id),
                Kind INTEGER NOT NULL CHECK (Kind IN (0, 1)),
                Status INTEGER NOT NULL CHECK (Status IN (0, 1)),
                Title TEXT NOT NULL,
                Description TEXT NOT NULL,
                Location TEXT NOT NULL,
                EventDate TEXT NOT NULL
            );
            INSERT OR IGNORE INTO Categories (Name) VALUES
                ('Aksesuar'), ('Elektronik'), ('Giyim'), ('Kırtasiye'), ('Matara ve yemek kapları'), ('Diğer');
            """;
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public IReadOnlyList<Category> ListCategories()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Categories ORDER BY Id;";
        using var reader = command.ExecuteReader();

        var categories = new List<Category>();
        while (reader.Read())
            categories.Add(new Category(reader.GetInt64(0), reader.GetString(1)));

        return categories;
    }

    public IReadOnlyList<ItemRecord> List()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT i.Id, i.CategoryId, c.Name, i.Kind, i.Status, i.Title, i.Description, i.Location, i.EventDate
            FROM Items AS i
            INNER JOIN Categories AS c ON i.CategoryId = c.Id
            ORDER BY i.EventDate DESC, i.Id DESC;
            """;
        using var reader = command.ExecuteReader();

        var items = new List<ItemRecord>();
        while (reader.Read())
        {
            items.Add(new ItemRecord
            {
                Id = reader.GetInt64(0),
                CategoryId = reader.GetInt64(1),
                CategoryName = reader.GetString(2),
                Kind = (RecordKind)reader.GetInt64(3),
                Status = (RecordStatus)reader.GetInt64(4),
                Title = reader.GetString(5),
                Description = reader.GetString(6),
                Location = reader.GetString(7),
                EventDate = DateOnly.ParseExact(reader.GetString(8), "yyyy-MM-dd", CultureInfo.InvariantCulture)
            });
        }

        return items;
    }

    public long Save(ItemRecord record)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();

        command.CommandText = record.Id == 0
            ? """
              INSERT INTO Items (CategoryId, Kind, Status, Title, Description, Location, EventDate)
              VALUES ($categoryId, $kind, $status, $title, $description, $location, $date)
              RETURNING Id;
              """
            : """
              UPDATE Items SET CategoryId = $categoryId, Kind = $kind, Status = $status,
                  Title = $title, Description = $description, Location = $location, EventDate = $date
              WHERE Id = $id
              RETURNING Id;
              """;

        if (record.Id != 0)
            command.Parameters.AddWithValue("$id", record.Id);
        command.Parameters.AddWithValue("$categoryId", record.CategoryId);
        command.Parameters.AddWithValue("$kind", (int)record.Kind);
        command.Parameters.AddWithValue("$status", (int)record.Status);
        command.Parameters.AddWithValue("$title", record.Title);
        command.Parameters.AddWithValue("$description", record.Description);
        command.Parameters.AddWithValue("$location", record.Location);
        command.Parameters.AddWithValue("$date", record.EventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        return command.ExecuteScalar() is long id
            ? id
            : throw new InvalidOperationException("Düzenlenecek kayıt bulunamadı.");
    }

    public void Delete(long id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Items WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);

        if (command.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Silinecek kayıt bulunamadı.");
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
