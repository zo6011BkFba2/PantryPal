using PantryPal.Models;
using PantryPal.Services.Abstractions;
using SQLite;

namespace PantryPal.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly SQLiteAsyncConnection _db;

        public SettingsService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db");
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<AppSettings>().Wait();

            // Ensure a single settings row exists
            var existing = _db.Table<AppSettings>().FirstOrDefaultAsync().GetAwaiter().GetResult();
            if (existing == null)
            {
                var defaults = new AppSettings(); // uses default values
                _db.InsertAsync(defaults).Wait();
            }

            // Lightweight migrations for new columns (SQLite only adds columns via ALTER TABLE)
            _ = EnsureColumnAsync("AppSettings", "EnableExpiringAlerts", "INTEGER");
            _ = EnsureColumnAsync("AppSettings", "EnableLowStockAlerts", "INTEGER");
            _ = EnsureColumnAsync("AppSettings", "SelectedHouseholdId", "INTEGER"); // NEW
        }

        private async Task EnsureColumnAsync(string table, string column, string type)
        {
            try
            {
                var info = await _db.QueryAsync<TableInfo>($"PRAGMA table_info({table})");
                var hasColumn = info.Any(c => string.Equals(c.name, column, StringComparison.OrdinalIgnoreCase));
                if (!hasColumn)
                {
                    await _db.ExecuteAsync($"ALTER TABLE {table} ADD COLUMN {column} {type} DEFAULT 0");
                }
            }
            catch
            {
                // best-effort; ignore if platform doesn't support pragma/alter
            }
        }

        private sealed class TableInfo
        {
            // columns per PRAGMA table_info: cid,name,type,notnull,dflt_value,pk
            public int cid { get; set; }
            public string name { get; set; } = "";
            public string type { get; set; } = "";
            public int notnull { get; set; }
            public string? dflt_value { get; set; }
            public int pk { get; set; }
        }

        public async Task<AppSettings> GetAsync()
        {
            var settings = await _db.Table<AppSettings>().FirstOrDefaultAsync();
            if (settings == null)
            {
                settings = new AppSettings();
                await _db.InsertAsync(settings);
            }
            return settings;
        }

        public async Task<int> SaveAsync(AppSettings settings)
        {
            // Upsert: if Id == 0, insert to get a valid PK; otherwise update
            if (settings.Id == 0)
            {
                await _db.InsertAsync(settings);
                return settings.Id;
            }
            else
            {
                return await _db.UpdateAsync(settings);
            }
        }
    }
}
