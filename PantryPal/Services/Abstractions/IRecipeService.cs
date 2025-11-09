using PantryPal.Models;

namespace PantryPal.Services.Abstractions
{
    public interface IRecipeService
    {
        Task<List<Recipe>> GetAllAsync();
        Task<Recipe?> GetByIdAsync(int id);
        Task AddAsync(Recipe recipe);
        Task UpdateAsync(Recipe recipe);
        Task DeleteAsync(int id);
        Task<List<Recipe>> SearchAsync(string term, string category);
        Task<List<string>> GetDistinctCategoriesAsync();
    }
}
