using ApiProductos.Models;

namespace ApiProductos.Services
{
    public interface IProductosService
    {
        /// <summary>
        /// Obtiene todos los productos desde la API remota.
        /// Devuelve una lista vacía si no hay datos o en caso de deserialización nula.
        /// </summary>
        Task<List<Producto>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}