using Customers.API.Application.Contracts;
using Shared;

namespace Customers.API.Application.Abstractions
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerDto>> CreateAsync(CreateCustomerRequest request);
        Task<ApiResponse<CustomerDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<CustomerDto>> GetByEmailAsync(string email);
        Task<ApiResponse<PagedResult<CustomerDto>>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
