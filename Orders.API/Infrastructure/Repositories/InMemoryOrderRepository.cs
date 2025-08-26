using Orders.API.Domain.Entities;
using Orders.API.Domain.Repositories;
using System.Collections.Concurrent;

namespace Orders.API.Infrastructure.Repositories
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        /// <summary>
        /// "Origen de dato" en memoria para pruebas
        /// TODO: Crear el otro repo para consultar de AZURE ------BORRAR
        /// </summary>
        private static readonly ConcurrentDictionary<Guid, Order> _store = new();

        public Task AddAsync(Order order)
        {
            _store[order.Id] = order;
            return Task.CompletedTask;
        }

        public Task<Order?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out Order? order);
            return Task.FromResult(order);
        }

        public Task<(IEnumerable<Order> items, int total)> GetPagedAsync(int pageNumber, int pageSize)
        {
            IOrderedEnumerable<Order> allOrdersSortedDesc = _store.Values.OrderByDescending(o => o.CreatedAt);
            int totalRecords = allOrdersSortedDesc.Count();
            IEnumerable<Order> pageData = allOrdersSortedDesc.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            return Task.FromResult((pageData, totalRecords));
        }
    }
}
