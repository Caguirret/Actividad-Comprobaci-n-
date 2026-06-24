using InstitutoApp.Common.Response;

namespace InstitutoApp.Common.Interfaces
{
    public interface IGenericRepository<E>
    {
        Task<List<E>> ObtenerTodosAsync();
        Task<E> ObtenerPorIdAsync(int id);
        Task<E> CrearAsync(E entity);
        Task<E> ActualizarAsync(E entity);
        Task<bool> EliminarAsync(int id);
    }
}