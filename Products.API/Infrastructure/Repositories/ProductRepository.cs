using Products.API.Domain.Common;
using Products.API.Domain.Entities;
using Products.API.Domain.Entities.ExternalDtos;
using Products.API.Domain.Repositories;
using Products.API.Infrastructure.Mappers;

namespace Products.API.Infrastructure.Repositories
{
    /// <summary>
    /// Implementación del repositorio de productos.
    /// Se conecta a la API externa (DummyJson) y transforma los datos
    /// al modelo de dominio interno.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(HttpClient httpClient, ILogger<ProductRepository> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene un producto específico desde la API externa y lo convierte
        /// al modelo
        /// </summary>
        /// /// <param name="id">Identificador del producto.</param>
        /// <returns>El producto encontrado o null si no existe.</returns>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            try
            {
                HttpResponseMessage apiResponse = await _httpClient.GetAsync($"products/{id}");

                if (apiResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogInformation("Producto con ID {ProductId} no encontrado.", id);
                    return null;
                }

                apiResponse.EnsureSuccessStatusCode();

                DummyProduct? dummy = await apiResponse.Content.ReadFromJsonAsync<DummyProduct>();

                return dummy?.ToProduct();
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error al consultar el producto con ID {ProductId}.", id);
                throw new Exception($"No se pudo obtener el producto con ID {id}.", ex);
            }
        }

        /// <summary>
        /// Obtiene los productos paginados desde la API externa y los convierte
        /// al modelo de dominio interno.
        /// </summary>
        /// <returns>Una lista de <see cref="Product"/>.</returns>
        public async Task<PagedResult<Product>> GetProductsAsync(int page, int recordsPerPage)
        {
            int skip = (page - 1) * recordsPerPage;
            string url = $"products?limit={recordsPerPage}&skip={skip}";

            try
            {
                HttpResponseMessage apiResponse = await _httpClient.GetAsync(url);

                if (apiResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("DummyJSON devolvió 404 para {Url}", url);
                    return new PagedResult<Product>
                    {
                        Items = Enumerable.Empty<Product>(),
                        PageNumber = page,
                        PageSize = recordsPerPage,
                        TotalCount = 0
                    };
                }

                apiResponse.EnsureSuccessStatusCode();

                DummyProductResponse? result = await apiResponse.Content.ReadFromJsonAsync<DummyProductResponse>();
            
                IEnumerable<Product> items = result?.Products?.ToProducts() ?? Enumerable.Empty<Product>();
                int total = result?.Total ?? 0;
                int limit = result?.Limit ?? 0;

                return new PagedResult<Product>
                {
                    Items = items,
                    PageNumber = page,
                    PageSize = limit,
                    TotalCount = total
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Error al consumir la API externa de productos.");
                throw new Exception("No se pudo obtener la lista de productos.", ex);
            }
        }
    }
}
