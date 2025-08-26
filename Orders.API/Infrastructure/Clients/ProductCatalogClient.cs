using Orders.API.Application.Abstractions;
using Shared;
using static System.Net.WebRequestMethods;

namespace Orders.API.Infrastructure.Clients
{
    public class ProductCatalogClient : IProductCatalogClient
    {
        private readonly HttpClient _http;

        public ProductCatalogClient(HttpClient http) => _http = http;

        /// <inheritdoc />
        public async Task<(bool found, string title, double price)> TryGetProductAsync(int productId)
        {
            ApiResponse<ProductResponse>? resp = await _http.GetFromJsonAsync<ApiResponse<ProductResponse>>($"/products/{productId}");
            if (resp?.Success == true && resp.Data is not null)
            {
                return (true, resp.Data.Title, resp.Data.Price);
            }
            return (false, "", 0);
        }

        /// <summary>
        /// Modelo de Producto
        /// </summary>
        private sealed class ProductResponse
        {
            /// <summary>
            /// Identificador único del producto.
            /// </summary>
            public int Id { get; init; }

            /// <summary>
            /// Nombre o título del producto.
            /// </summary>
            public string Title { get; init; } = string.Empty;

            /// <summary>
            /// Descripción detallada del producto.
            /// </summary>
            public string Description { get; init; } = string.Empty;

            /// <summary>
            /// Precio base del producto.
            /// </summary>
            public double Price { get; init; }

            /// <summary>
            /// Categoría a la que pertenece el producto.
            /// </summary>
            public string Category { get; init; } = string.Empty;

            /// <summary>
            /// URL de la imagen principal del producto.
            /// </summary>
            public string MainImage { get; init; } = string.Empty;
        }
    }
}
