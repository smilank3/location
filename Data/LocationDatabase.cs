using HeatMapApp.Models;
using SQLite;

namespace HeatMapApp.Data;

public class LocationDatabase
{
    private SQLiteAsyncConnection? _db;

    private async Task Init()
    {
        if (_db is not null) return;

        var path = Path.Combine(FileSystem.AppDataDirectory, "locations.db3");
        _db = new SQLiteAsyncConnection(path);
        await _db.CreateTableAsync<LocationRecord>();
    }

    public async Task SaveAsync(LocationRecord record)
    {
        await Init();
        await _db!.InsertAsync(record);
    }

    public async Task<List<LocationRecord>> GetAllAsync()
    {
        await Init();
        return await _db!.Table<LocationRecord>().ToListAsync();
    }

    public async Task ClearAsync()
    {
        await Init();
        await _db!.DeleteAllAsync<LocationRecord>();
    }
}
