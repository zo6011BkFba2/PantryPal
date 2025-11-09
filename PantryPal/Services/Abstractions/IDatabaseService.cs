using System.Threading.Tasks;

namespace PantryPal.Services.Abstractions
{
    public interface IDatabaseService
    {
        Task<string> TestConnectionAsync();
    }
}
