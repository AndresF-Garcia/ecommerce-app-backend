using Products.API.Domain.Common;
using Products.API.Domain.Entities;

namespace Products.API.Domain.Repositories
{
    public interface IProductRepository
    {
        /// <summary>
        /// Obtiene productos paginados desde el origen externo.
        /// </summary>
        Task<PagedResult<Product>> GetProductsAsync(int page, int recordsPerPage);

        /// <summary>
        /// Obtiene un producto por ID.
        /// </summary>
        Task<Product?> GetProductByIdAsync(int id);
    }
}
