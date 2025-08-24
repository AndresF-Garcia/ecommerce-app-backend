using Products.API.Domain.Entities;
using Products.API.Domain.Entities.ExternalDtos;

namespace Products.API.Infrastructure.Mappers
{
    /// <summary>
    /// Mapper encargado de transformar objetos de la API externa
    /// (DummyProduct) a nuestro modelo de dominio interno (Product).
    /// </summary>
    public static class ProductMapper
    {
        /// <summary>
        /// Convierte un DummyProduct en un Product interno.
        /// </summary>
        public static Product ToProduct(this DummyProduct dummy)
        {
            return new Product
            {
                Id = dummy.Id,
                Title = dummy.Title,
                Description = dummy.Description,
                Price = dummy.Price,
                Category = dummy.Category,
                MainImage = dummy.Thumbnail
            };
        }

        /// <summary>
        /// Convierte una colección de DummyProducts en una lista de Products internos.
        /// </summary>
        public static IEnumerable<Product> ToProducts(this List<DummyProduct> dummies)
        {
            return dummies.Select(d => d.ToProduct());
        }
    }
}
