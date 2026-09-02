namespace MiniCommerce.Orders.Api.Services
{
    public class Customer
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }

    public class CustomerService
    {
        private readonly HttpClient _httpClient;

        public CustomerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Customer?> GetCustomerAsync(Guid customerId)
        {
            return await _httpClient.GetFromJsonAsync<Customer>(
                $"api/Customers/{customerId}");
        }
    }
}
