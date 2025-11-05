using SQLite;

namespace PantryPal.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _db;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pantrypal.db3");
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<TestRecord>();
        }

        public async Task<string> TestConnectionAsync()
        {
            try
            {
                await InitializeAsync();
                var record = new TestRecord { Message = "Hello from SQLite" };
                await _db.InsertAsync(record);

                var count = await _db.Table<TestRecord>().CountAsync();
                return $"✅ SQLite available. Records: {count}";
            }
            catch (Exception ex)
            {
                return $"❌ SQLite error: {ex.Message}";
            }
        }

        private class TestRecord
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }
            public string Message { get; set; } = "";
        }
    }
}
