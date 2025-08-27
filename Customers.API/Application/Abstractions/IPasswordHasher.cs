namespace Customers.API.Application.Abstractions
{
    /// <summary>
    /// Abstracción para hash y verify de contraseñas
    /// </summary>
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
