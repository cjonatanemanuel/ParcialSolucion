using ApiProductos.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace ApiProductos.Services
{
    public class ProductosService : IProductosService
    {
        private readonly HttpClient _httpClient;
        private const string Endpoint = "productos";

        public ProductosService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Producto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            // Usamos PropertyNameCaseInsensitive para mayor tolerancia a diferencias en JSON
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var resultado = await _httpClient.GetFromJsonAsync<List<Producto>>(Endpoint, options, cancellationToken);
            return resultado ?? new List<Producto>();
        }
    }
}