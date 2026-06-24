using InstitutoApp.Common.Response;
using InstitutoApp.DTOs.Matricula;

namespace InstitutoApp.Common.Interfaces
{
    public interface IMatriculaService
    {
        Task<Response<List<MatriculaResponseDTO>>> ObtenerTodosAsync();
        Task<Response<MatriculaResponseDTO>> ObtenerPorIdAsync(int id);
        Task<Response<MatriculaResponseDTO>> CrearAsync(MatriculaCreateDTO entity);
        Task<Response<bool>> EliminarAsync(int id);
    }
}