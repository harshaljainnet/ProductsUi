using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductsUi.Models;
using ProductsUi.Services;

namespace ProductsUi.Pages
{
    public class CreateModel : PageModel
    {
        private readonly ProductApiService _api;

        public CreateModel(ProductApiService api)
        {
            _api = api;
        }

        [BindProperty]
        public ProductRequestDto Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            await _api.CreateAsync(Input);

            return RedirectToPage("/Index");
        }
    }
}
