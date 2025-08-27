namespace Customers.API.Domain.Entities
{
    /// <summary>
    /// Entidad Customer
    /// </summary>
    public class Customer
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; private set; } = "";
        public string Email { get; private set; } = "";
        public string PasswordHash { get; private set; } = "";

        public Customer(string name, string email, string passwordHash)
        {
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
        }

        public void UpdateName(string name)
        {
            Name = name;
            //TODO: Validar nombre no repetido
        }
    }
}
