using SQLite;

namespace GeoGuide.Mobile.Features.Sync;

/// <summary>SQLite file on the phone: the last places and tours received, listening logs not sent yet, the stamps and the stories heard.</summary>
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

    public async Task<IReadOnlyList<SavedStamp>> GetStampsAsync()
    {
        var connection = await _connection.Value;
        return await connection.Table<SavedStamp>().ToListAsync();
    }

    public async Task SaveStampAsync(SavedStamp stamp)
    {
        var connection = await _connection.Value;
        await connection.InsertOrReplaceAsync(stamp);
    }

    public async Task<IReadOnlyList<HeardStory>> GetHeardStoriesAsync()
    {
        var connection = await _connection.Value;
        return await connection.Table<HeardStory>().ToListAsync();
    }

    public async Task SaveHeardStoryAsync(Guid storyId)
    {
        var connection = await _connection.Value;
        await connection.InsertOrReplaceAsync(new HeardStory { StoryId = storyId.ToString() });
    }

    private static async Task<SQLiteAsyncConnection> OpenAsync()
    {
        var connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "geoguide.db3"));
        await connection.CreateTableAsync<SavedPois>();
        await connection.CreateTableAsync<SavedTours>();
        await connection.CreateTableAsync<PendingLog>();
        await connection.CreateTableAsync<SavedStamp>();
        await connection.CreateTableAsync<HeardStory>();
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

/// <summary>Exists only on this phone, so changes to this table must keep the rows that are already there.</summary>
public sealed class SavedStamp
{
    [PrimaryKey]
    public string PoiId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string EarnedAt { get; set; } = string.Empty;
    public bool OnSite { get; set; }
}

/// <summary>Exists only on this phone, like <see cref="SavedStamp"/>.</summary>
public sealed class HeardStory
{
    [PrimaryKey]
    public string StoryId { get; set; } = string.Empty;
}
