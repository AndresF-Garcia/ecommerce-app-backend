using Orders.API.Application.Contracts;
using Shared;

namespace Orders.API.Domain.Services
{
    /// <summary>Lógica de negocio para órdenes.</summary>
    public interface IOrderService
    {
        /// <summary>
        /// Crea una orden validando cada producto contra el catálogo.
        /// </summary>
        Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderRequest request);
        Task<ApiResponse<OrderDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<PagedResult<OrderDto>>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
