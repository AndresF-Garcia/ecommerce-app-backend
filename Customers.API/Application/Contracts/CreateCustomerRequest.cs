namespace Customers.API.Application.Contracts
{
    public class CreateCustomerRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
