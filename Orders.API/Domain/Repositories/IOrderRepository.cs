using Orders.API.Domain.Entities;

namespace Orders.API.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(Guid id);
        Task<(IEnumerable<Order> items, int total)> GetPagedAsync(int pageNumber, int pageSize);
    }
}
