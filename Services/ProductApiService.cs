using System.Net.Http.Json;
using ProductsUi.Models;

namespace ProductsUi.Services
{
    public class ProductApiService
    {
        private readonly HttpClient _http;

        public ProductApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<IEnumerable<ProductResponseDto>>("Products")
                   ?? Enumerable.Empty<ProductResponseDto>();
        }

        public async Task<ProductResponseDto?> CreateAsync(ProductRequestDto dto)
        {
            var response = await _http.PostAsJsonAsync("Products", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductResponseDto>();
        }
    }
}