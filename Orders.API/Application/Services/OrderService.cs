using Orders.API.Application.Abstractions;
using Orders.API.Application.Contracts;
using Orders.API.Domain.Entities;
using Orders.API.Domain.Repositories;
using Orders.API.Domain.Services;
using Shared;

namespace Orders.API.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IProductCatalogClient _catalog;

        public OrderService(IOrderRepository repo, IProductCatalogClient catalog)
        {
            _repo = repo;
            _catalog = catalog;
        }

        /// <inheritdoc />
        public async Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderRequest request)
        {
            if (request.Items is null || request.Items.Count == 0)
            {
                return ApiResponse<OrderDto>.Fail("La orden debe tener al menos un ítem.");
            }

            Order order = new() { CustomerEmail = request.CustomerEmail };

            foreach (CreateOrderItem orderItem in request.Items)
            {
                if (orderItem.Quantity <= 0) return ApiResponse<OrderDto>.Fail("Cantidad inválida.");

                var (found, title, price) = await _catalog.TryGetProductAsync(orderItem.ProductId);
                if (!found)
                {
                    return ApiResponse<OrderDto>.Fail($"Producto {orderItem.ProductId} no existe.");
                }

                order.Items.Add(new OrderItem
                {
                    ProductId = orderItem.ProductId,
                    ProductTitle = title,
                    Quantity = orderItem.Quantity,
                    UnitPrice = price
                });
            }

            await _repo.AddAsync(order);

            return ApiResponse<OrderDto>.Ok(ToDto(order), "Orden creada");
        }

        public async Task<ApiResponse<OrderDto>> GetByIdAsync(Guid id)
        {
            Order? order = await _repo.GetByIdAsync(id);
            return 
                order is null
                ? ApiResponse<OrderDto>.Fail("Orden no encontrada")
                : ApiResponse<OrderDto>.Ok(ToDto(order));
        }

        public async Task<ApiResponse<PagedResult<OrderDto>>> GetPagedAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return ApiResponse<PagedResult<OrderDto>>.Fail("pageNumber y pageSize debe ser mayor que 0.");
            }

            var (items, total) = await _repo.GetPagedAsync(pageNumber, pageSize);

            PagedResult<OrderDto> result = new()
            {
                Items = items.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = total
            };

            return ApiResponse<PagedResult<OrderDto>>.Ok(result);
        }

        /// <summary>
        /// Mapper de Order a OrderDto
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private static OrderDto ToDto(Order order) => new()
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            CustomerEmail = order.CustomerEmail,
            Total = order.Total,
            Items = order.Items.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductTitle = i.ProductTitle,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
}
