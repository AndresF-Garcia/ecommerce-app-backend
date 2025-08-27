using Customers.API.Domain.Entities;
using Customers.API.Domain.Repositories;
using System.Collections.Concurrent;

namespace Customers.API.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio en memoria para la dev
    /// </summary>
    public class InMemoryCustomerRepository : ICustomerRepository
    {
        private static readonly ConcurrentDictionary<Guid, Customer> _byId = new();
        private static readonly ConcurrentDictionary<string, Guid> _byEmail = new(StringComparer.OrdinalIgnoreCase);

        public Task AddAsync(Customer customer)
        {
            _byId[customer.Id] = customer;
            _byEmail[customer.Email] = customer.Id;
            return Task.CompletedTask;
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {
            bool exists = _byEmail.ContainsKey(email);
            return Task.FromResult(exists);
        }

        //Ejemplo de mala practica: Variables con abreviaciones
        public Task<Customer?> GetByEmailAsync(string email)
        {
            if (_byEmail.TryGetValue(email, out var id) && _byId.TryGetValue(id, out var c))
            {
                return Task.FromResult<Customer?>(c);
            }
            return Task.FromResult<Customer?>(null);
        }

        public Task<Customer?> GetByIdAsync(Guid id)
        {
            _byId.TryGetValue(id, out var customer);
            return Task.FromResult(customer);
        }

        public Task<(IEnumerable<Customer> items, int total)> GetPagedAsync(int pageNumber, int pageSize)
        {
            IOrderedEnumerable<Customer> allCustomersSort = _byId.Values.OrderBy(c => c.Name);
            int total = allCustomersSort.Count();
            IEnumerable<Customer> page = allCustomersSort.Skip((pageNumber - 1) * pageSize).Take(pageSize);
            return Task.FromResult((page, total));
        }
    }
}
