using System.Net;

namespace MiniCommerce.Orders.Api.Services
{
    public class CatalogProduct
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }

    public class CatalogService
    {
        private readonly HttpClient _httpClient;

        public CatalogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CatalogProduct?> GetCatalogProductAsync(Guid productId)
        {
            var response = await _httpClient.GetAsync($"api/Products/{productId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<CatalogProduct>();
        }
    }
}
