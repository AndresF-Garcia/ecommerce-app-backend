namespace Orders.API.Application.Abstractions
{
    /// <summary>
    /// Puerto para consultar productos.
    /// </summary>
    public interface IProductCatalogClient
    {
        /// <summary>
        /// Intenta obtener un producto del carrito por ID.
        /// </summary>
        Task<(bool found, string title, double price)> TryGetProductAsync(int productId);
    }
}
