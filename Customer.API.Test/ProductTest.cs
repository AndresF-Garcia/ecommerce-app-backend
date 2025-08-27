using Moq;
using Products.API.Application.Services;
using Products.API.Domain.Entities;
using Products.API.Domain.Repositories;
using Shared;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Products.Tests.Application
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repositoryMock;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repositoryMock = new Mock<IProductRepository>();
            _service = new ProductService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetPagedAsync_ShouldReturnProducts_WhenRepositoryReturnsData()
        {
            // Arrange
            var products = new List<Product>
            {
                new Product { Id = 1, Title = "Producto 1", Description = "Desc 1", Price = 100 },
                new Product { Id = 2, Title = "Producto 2", Description = "Desc 2", Price = 200 }
            };

            var pagedResult = new PagedResult<Product> { Items = products, PageNumber = 1, PageSize = 10, TotalCount = products.Count };

            _repositoryMock
                .Setup(r => r.GetProductsAsync(1, 10))
                .ReturnsAsync(pagedResult);

            // Act
            ApiResponse<PagedResult<Product>> result = await _service.GetProductsAsync(1, 10);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result?.Data?.Items.Count());
            Assert.Equal("Producto 1", result?.Data?.Items.First().Title);
        }

    }
}
