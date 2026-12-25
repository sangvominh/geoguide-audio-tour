using SQLite;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>SQLite file on the phone: the last places and tours received, and listening logs not sent yet.</summary>
public sealed class LocalDatabase
{
    private readonly Lazy<Task<SQLiteAsyncConnection>> _connection = new(OpenAsync);

    public async Task<string?> GetPoisJsonAsync()
    {
        var connection = await _connection.Value;
        return (await connection.FindAsync<SavedPois>(SavedPois.OnlyId))?.Json;
    }

    public async Task SavePoisJsonAsync(string json)
    {
        var connection = await _connection.Value;
        await connection.InsertOrReplaceAsync(new SavedPois { Json = json });
    }

    public async Task<string?> GetToursJsonAsync()
    {
        var connection = await _connection.Value;
        return (await connection.FindAsync<SavedTours>(SavedTours.OnlyId))?.Json;
    }

    public async Task SaveToursJsonAsync(string json)
    {
        var connection = await _connection.Value;
        await connection.InsertOrReplaceAsync(new SavedTours { Json = json });
    }

    public async Task AddPendingLogAsync(PendingLog log)
    {
        var connection = await _connection.Value;
        await connection.InsertAsync(log);
    }

    public async Task<IReadOnlyList<PendingLog>> GetPendingLogsAsync()
    {
        var connection = await _connection.Value;
        return await connection.Table<PendingLog>().ToListAsync();
    }

    public async Task DeletePendingLogAsync(PendingLog log)
    {
        var connection = await _connection.Value;
        await connection.DeleteAsync(log);
    }

    private static async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "geoguide.db3"));
        await connection.CreateTableAsync<SavedPois>();
        await connection.CreateTableAsync<SavedTours>();
        await connection.CreateTableAsync<PendingLog>();
        return connection;
    }
}

public sealed class SavedPois
{
    public const int OnlyId = 1;

    [PrimaryKey]
    public int Id { get; set; } = OnlyId;
    public string Json { get; set; } = string.Empty;
}

public sealed class SavedTours
{
    public const int OnlyId = 1;

    [PrimaryKey]
    public int Id { get; set; } = OnlyId;
    public string Json { get; set; } = string.Empty;
}

public sealed class PendingLog
{
    [PrimaryKey]
    public string Id { get; set; } = string.Empty;
    public string Json { get; set; } = string.Empty;
}
