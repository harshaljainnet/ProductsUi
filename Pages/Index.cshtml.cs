using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductsUi.Models;
using ProductsUi.Services;

namespace ProductsUi.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ProductApiService _api;

        public IndexModel(ProductApiService api)
        {
            _api = api;
        }

        public IEnumerable<ProductResponseDto> Products { get; set; } = new List<ProductResponseDto>();

        public async Task OnGet()
        {
            Products = await _api.GetAllAsync();
        }
    }
}
