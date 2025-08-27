using Customers.API.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Customers.Tests.Domain;

public class CustomerTests
{
    [Fact]
    public void CreateCustomer_Should_HaveUniqueId()
    {
        // Arrange
        var customer1 = new Customer("A", "a@test.com", "123");
        var customer2 = new Customer("B", "b@test.com", "123");

        // Assert
        customer1.Id.Should().NotBeEmpty();
        customer2.Id.Should().NotBeEmpty();
        customer1.Id.Should().NotBe(customer2.Id);
    }

    
}
