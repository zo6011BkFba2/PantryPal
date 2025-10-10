using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;

namespace PantryPal.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("pantrypal-db")
                ?? throw new InvalidOperationException("Connection string 'pantrypal-db' not found.");
        }

        public async Task<string> TestConnectionAsync()
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("SELECT name FROM sys.databases WHERE name IN ('pantrypal-db')", conn);
                var result = await cmd.ExecuteScalarAsync();

                return $"✅ Connected! Database: {result}";
            }
            catch (Exception ex)
            {
                return $"❌ Connection failed: {ex.Message}";
            }
        }
    }
}
