namespace Products.API.Domain.Entities
{
    /// <summary>
    /// Entidad que representa un producto de nuestra tienda
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Nombre o título del producto.
        /// </summary>
        public string Title { get; init; } = string.Empty;

        /// <summary>
        /// Descripción detallada del producto.
        /// </summary>
        public string Description { get; init; } = string.Empty;

        /// <summary>
        /// Precio base del producto.
        /// </summary>
        public double Price { get; init; }

        /// <summary>
        /// Categoría a la que pertenece el producto.
        /// </summary>
        public string Category { get; init; } = string.Empty;

        /// <summary>
        /// URL de la imagen principal del producto.
        /// </summary>
        public string MainImage { get; init; } = string.Empty;
    }
}
