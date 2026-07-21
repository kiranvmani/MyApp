using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Web.Models;

namespace MyApp.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(IHttpClientFactory httpClientFactory, ILogger<IndexModel> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public List<Product> Products { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient("Api");
            var result = await client.GetFromJsonAsync<List<Product>>("api/products");
            Products = result ?? new List<Product>();
        }
        catch (Exception ex)
        {
            // Common cause: MyApp.Api isn't running yet, or the port doesn't match appsettings.json
            _logger.LogError(ex, "Failed to fetch products from the API.");
        }
    }
}
