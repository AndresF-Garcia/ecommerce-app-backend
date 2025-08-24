using Products.API.Domain.Common;
using Products.API.Domain.Entities;
using Products.API.Domain.Repositories;
using Products.API.Domain.Services;

namespace Products.API.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<ApiResponse<PagedResult<Product>>> GetProductsAsync(int page, int recordsPerPage)
        {
            if (page <= 0 || recordsPerPage <= 0)
            {
                return ApiResponse<PagedResult<Product>>.Fail("pageNumber y pageSize deben ser > 0.");
            }

            PagedResult<Product> dummyProductsResponse = await _repository.GetProductsAsync(page, recordsPerPage);

            return ApiResponse<PagedResult<Product>>.Ok(dummyProductsResponse);
        }

        /// <inheritdoc />
        public async Task<ApiResponse<Product>> GetProductByIdAsync(int id)
        {
            if (id <= 0)
            {
                return ApiResponse<Product>.Fail("El id debe ser > 0.");
            }

            Product? product = await _repository.GetProductByIdAsync(id);

            return product is null
                ? ApiResponse<Product>.Fail("Producto no encontrado.")
                : ApiResponse<Product>.Ok(product);

        }
    }
}
