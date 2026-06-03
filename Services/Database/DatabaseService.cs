using SQLite;

namespace Bomboclead.App.Services.Database;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;

    public DatabaseService()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "bomboclead.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        _database.CreateTableAsync<AppUser>().Wait();
        _database.CreateTableAsync<MenstrualCycleLocal>().Wait();
    }

    public async Task<int> RegisterUserAsync(AppUser user)
    {
        return await _database.InsertAsync(user);
    }

    public async Task<AppUser?> LoginAsync(string email, string password)
    {
        return await _database.Table<AppUser>()
            .Where(u => u.Email == email && u.Password == password)
            .FirstOrDefaultAsync();
    }

    public async Task<AppUser?> GetUserByEmailAsync(string email)
    {
        return await _database.Table<AppUser>()
            .Where(u => u.Email == email)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveCycleAsync(MenstrualCycleLocal cycle)
    {
        return await _database.InsertAsync(cycle);
    }

    public async Task<List<MenstrualCycleLocal>> GetCyclesAsync()
    {
        return await _database.Table<MenstrualCycleLocal>()
            .OrderByDescending(c => c.StartDate)
            .ToListAsync();
    }

    public async Task<int> DeleteCycleAsync(MenstrualCycleLocal cycle)
    {
        return await _database.DeleteAsync(cycle);
    }
    public async Task<int> UpdateCycleAsync(MenstrualCycleLocal cycle)
    {
        return await _database.UpdateAsync(cycle);
    }
}

public class AppUser
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    [Indexed]
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
    public bool UseBiometricLogin { get; set; }
}

public class MenstrualCycleLocal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int CycleLength { get; set; }

    public string MainSymptom { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public DateTime NextPeriodDate { get; set; }
}