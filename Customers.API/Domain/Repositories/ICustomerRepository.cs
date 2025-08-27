using Customers.API.Domain.Entities;

namespace Customers.API.Domain.Repositories
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<bool> ExistsByEmailAsync(string email);
        Task<(IEnumerable<Customer> items, int total)> GetPagedAsync(int pageNumber, int pageSize);
    }
}
