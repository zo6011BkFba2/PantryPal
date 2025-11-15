// Services/Abstractions/IBarcodeService.cs
namespace PantryPal.Services.Abstractions
{
    public interface IBarcodeService
    {
        // Returns a normalized code (e.g., UPC/EAN) or null if canceled/unavailable
        Task<string?> ScanAsync();

        // Optional: simple resolver for common UPC->item templates (stub)
        Task<(string Name, string Category, string Unit)?> ResolveAsync(string code);
    }
}
