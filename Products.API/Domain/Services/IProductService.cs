using Products.API.Domain.Entities;
using Shared;

namespace Products.API.Domain.Services
{
    /// <summary>
    /// Define las operaciones disponibles sobre los productos.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Obtiene la lista de los productos paginada.
        /// </summary>
        Task<ApiResponse<PagedResult<Product>>> GetProductsAsync(int pageNumber, int pageSize);

        /// <summary>
        /// Obtiene un producto específico por su identificador.
        /// </summary>
        Task<ApiResponse<Product>> GetProductByIdAsync(int id);
    }
}
