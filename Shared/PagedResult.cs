using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Representa un resultado paginado de una colección.
    /// </summary>
    /// <typeparam name="T">Tipo de los elementos.</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Lista de elementos.
        /// </summary>
        public IEnumerable<T> Items { get; set; } = [];

        /// <summary>
        /// Número de la página actual.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Tamaño de la página (cantidad de registros por página).
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Cantidad total de registros disponibles.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Cantidad total de páginas disponibles.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
