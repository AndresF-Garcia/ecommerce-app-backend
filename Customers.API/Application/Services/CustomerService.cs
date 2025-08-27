using Customers.API.Application.Abstractions;
using Customers.API.Application.Contracts;
using Customers.API.Domain.Entities;
using Customers.API.Domain.Repositories;
using Shared;
using System.Text.RegularExpressions;

namespace Customers.API.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;
        private readonly IPasswordHasher _hasher;

        public CustomerService(ICustomerRepository repo, IPasswordHasher hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }

        public async Task<ApiResponse<CustomerDto>> CreateAsync(CreateCustomerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                return ApiResponse<CustomerDto>.Fail("Name is required.");
            }

            if (!IsValidEmail(request.Email))
            {
                return ApiResponse<CustomerDto>.Fail("Invalid email.");
            }

            if (request.Password is null || request.Password.Length < 6)
            {
                return ApiResponse<CustomerDto>.Fail("Password must be at least 6 characters.");
            }

            // Evitar duplicados por email
            if (await _repo.ExistsByEmailAsync(request.Email))
            {
                return ApiResponse<CustomerDto>.Fail("Email already registered.");
            }

            string hash = _hasher.Hash(request.Password);
            var customer = new Customer(request.Name, request.Email, hash);
            await _repo.AddAsync(customer);

            return ApiResponse<CustomerDto>.Ok(ToDto(customer), "Customer created.");
        }

        public async Task<ApiResponse<CustomerDto>> GetByEmailAsync(string email)
        {
            Customer? customer = await _repo.GetByEmailAsync(email);
            return customer is null
                ? ApiResponse<CustomerDto>.Fail("Customer not found.")
                : ApiResponse<CustomerDto>.Ok(ToDto(customer));
        }

        public async Task<ApiResponse<CustomerDto>> GetByIdAsync(Guid id)
        {
            Customer? customer = await _repo.GetByIdAsync(id);
            return 
                customer is null
                ? ApiResponse<CustomerDto>.Fail("Customer not found.")
                : ApiResponse<CustomerDto>.Ok(ToDto(customer));
        }

        public async Task<ApiResponse<PagedResult<CustomerDto>>> GetPagedAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                return ApiResponse<PagedResult<CustomerDto>>.Fail("pageNumber and pageSize must be > 0.");
            }

            var (items, total) = await _repo.GetPagedAsync(pageNumber, pageSize);

            PagedResult<CustomerDto> result = new()
            {
                Items = items.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = total
            };

            return ApiResponse<PagedResult<CustomerDto>>.Ok(result);
        }

        private static CustomerDto ToDto(Customer c) => new()
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email
        };

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
