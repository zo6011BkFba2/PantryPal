using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PantryPal.Services.Abstractions;

namespace PantryPal.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly IConfiguration _config;

        public DatabaseService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<string> TestConnectionAsync()
        {
            var connString = _config.GetConnectionString("pantrypal-db") ?? "";
            var host = ParseHost(connString);
            var dbName = ParseDatabaseName(connString);

            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(host, 1433); // Azure SQL default port

                return $"✅ Reachable Azure SQL host.\n" +
                       $"• Host: {host}\n" +
                       $"• Database: {dbName}\n" +
                       $"• Port: 1433";
            }
            catch (Exception ex)
            {
                return $"❌ Could not reach Azure SQL host.\n" +
                       $"• Host: {host}\n" +
                       $"• Database: {dbName}\n" +
                       $"• Error: {ex.Message}";
            }
        }

        private static string ParseDatabaseName(string connString)
        {
            var marker = "Initial Catalog=";
            var i = connString.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (i < 0) return "Unknown";
            i += marker.Length;
            var j = connString.IndexOf(';', i);
            return (j > i) ? connString.Substring(i, j - i) : connString.Substring(i);
        }

        private static string ParseHost(string connString)
        {
            var marker = "Server=";
            var i = connString.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (i < 0) return "Unknown";
            i += marker.Length;
            var j = connString.IndexOf(';', i);
            var raw = (j > i) ? connString.Substring(i, j - i) : connString.Substring(i);
            raw = raw.Trim();

            if (raw.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
                raw = raw.Substring(4);

            var comma = raw.IndexOf(',');
            if (comma >= 0) raw = raw.Substring(0, comma);

            return raw;
        }
    }
}
