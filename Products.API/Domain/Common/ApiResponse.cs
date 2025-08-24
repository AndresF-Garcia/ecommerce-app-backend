namespace Products.API.Domain.Common
{
    /// <summary>
    /// Objeto de respuesta estándar para los endpoints de la API de productos.
    /// </summary>
    /// <typeparam name="T">Tipo del dato contenido en la respuesta.</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indica si la operación fue exitosa.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje opcional con detalles del resultado.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Datos devueltos por la operación (puede ser null en caso de error).
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// Crea una respuesta de éxito.
        /// </summary>
        public static ApiResponse<T> Ok(T data, string message = "")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message
            };
        }

        /// <summary>
        /// Crea una respuesta de error.
        /// </summary>
        public static ApiResponse<T> Fail(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Data = default,
                Message = message
            };
        }
    }
}
