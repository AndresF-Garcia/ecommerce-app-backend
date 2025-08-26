using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Orders.API.Application.Contracts;
using Orders.API.Domain.Services;
using Shared;

namespace Orders.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService) => _orderService = orderService;

        /// <summary>
        /// Crea una nueva orden.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Create([FromBody] CreateOrderRequest request)
        {
            var resp = await _orderService.CreateAsync(request);
            if (!resp.Success)
            {
                return BadRequest(resp);
            }
            return Ok(resp);
        }

        /// <summary>
        /// Obtiene una orden por ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(Guid id)
        {
            ApiResponse<OrderDto> resp = await _orderService.GetByIdAsync(id);
            if (!resp.Success)
            {
                return NotFound(resp);
            }
            return Ok(resp);
        }

        /// <summary>
        /// Lista órdenes paginadas.
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetPaged([FromQuery] int page = 1, [FromQuery] int recordsPerPage = 10)
        {
            var resp = await _orderService.GetPagedAsync(page, recordsPerPage);
            if (!resp.Success)
            {
                return BadRequest(resp);
            }
            return Ok(resp);
        }

    }
}
