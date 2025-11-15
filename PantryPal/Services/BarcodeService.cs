// Services/BarcodeService.cs
using PantryPal.Services.Abstractions;
using Microsoft.JSInterop;

namespace PantryPal.Services
{
    public class BarcodeService : IBarcodeService
    {
        private readonly IJSRuntime _js;

        public BarcodeService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task<string?> ScanAsync()
        {
            // Calls JS stub; returns a fake code or null
            try
            {
                return await _js.InvokeAsync<string?>("ppBarcode.scan");
            }
            catch
            {
                return null;
            }
        }

        // Extremely simple, local stub resolver. Expand with real datasets later.
        public Task<(string Name, string Category, string Unit)?> ResolveAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Task.FromResult<(string, string, string)?>(null);

            var c = code.Trim();
            // Sample mappings (fake UPCs)
            return Task.FromResult<(string, string, string)?>(c switch
            {
                "036000291452" => ("Coca-Cola 12oz can", "Beverages", "pcs"),
                "049000042516" => ("Diet Coke 12oz can", "Beverages", "pcs"),
                "041302000153" => ("Whole Milk 1 gal", "Dairy", "gal"),
                "000000000000" => ("Sample Item", "General", "pcs"),
                _ => ("Unknown item (" + c + ")", "Uncategorized", "pcs")
            });
        }
    }
}
