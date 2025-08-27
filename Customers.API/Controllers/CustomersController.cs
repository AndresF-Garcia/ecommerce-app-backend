using Customers.API.Application.Abstractions;
using Customers.API.Application.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace Customers.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _svc;
        public CustomersController(ICustomerService svc) => _svc = svc;

        /// <summary>
        /// Crea un nuevo cliente (registra nombre, email y password).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Create([FromBody] CreateCustomerRequest request)
        {
            var resp = await _svc.CreateAsync(request);
            if (!resp.Success) return BadRequest(resp);
            return Ok(resp);
        }

        /// <summary>
        /// Obtiene un cliente por ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(Guid id)
        {
            var resp = await _svc.GetByIdAsync(id);
            if (!resp.Success) return NotFound(resp);
            return Ok(resp);
        }

        /// <summary>Obtiene un cliente por email.</summary>
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> GetByEmail(string email)
        {
            var resp = await _svc.GetByEmailAsync(email);
            if (!resp.Success) return NotFound(resp);
            return Ok(resp);
        }

        /// <summary>Lista clientes paginados.</summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var resp = await _svc.GetPagedAsync(page, pageSize);
            if (!resp.Success) return BadRequest(resp);
            return Ok(resp);
        }
    }
}
