using Microsoft.AspNetCore.Mvc;
using Products.API.Application.Services;
using Products.API.Domain.Common;
using Products.API.Domain.Entities;
using Products.API.Domain.Services;

namespace Products.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService) => _productService = productService;

        /// <summary>
        /// Obtiene la lista de productos paginada.
        /// </summary>
        /// <param name="pageNumber">Número de la página (1 en adelante).</param>
        /// <param name="recordsPerPage">Cantidad de registros por página.</param>
        /// <returns>Lista paginada de productos.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<Product>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<Product>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<PagedResult<Product>>>> GetProducts([FromQuery] int page = 1, [FromQuery] int recordsPerPage = 10)
        {
            var result = await _productService.GetProductsAsync(page, recordsPerPage);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un producto específico por ID.
        /// </summary>
        /// <param name="id">Identificador del producto.</param>
        /// <returns>El producto solicitado.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Product>>> GetById(int id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

    }
}
