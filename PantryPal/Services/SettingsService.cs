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
