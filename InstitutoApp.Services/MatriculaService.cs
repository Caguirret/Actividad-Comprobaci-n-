using AutoMapper;
using InstitutoApp.Common.Exceptions;
using InstitutoApp.Common.Interfaces;
using InstitutoApp.Common.Response;
using InstitutoApp.DTOs.Matricula;
using InstitutoApp.Entities;

namespace InstitutoApp.Services
{
    public class MatriculaService : IMatriculaService
    {
        private readonly IGenericRepository<Matricula> _matriculaRepo;

        private readonly IGenericRepository<Estudiante> _estudianteRepo;

        private readonly IGenericRepository<Curso> _cursoRepo;

        private readonly IMapper _mapper;

        public MatriculaService(IGenericRepository<Matricula> matriculaRepo,
            IGenericRepository<Estudiante> estudianteRepo,
            IGenericRepository<Curso> cursoRepo,
            IMapper mapper)
        {
            _matriculaRepo = matriculaRepo;
            _estudianteRepo = estudianteRepo;
            _cursoRepo = cursoRepo;
            _mapper = mapper;
        }

        public async Task<Response<List<MatriculaResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _matriculaRepo.ObtenerTodosAsync();
            return new Response<List<MatriculaResponseDTO>>
            {
                Data = _mapper.Map<List<MatriculaResponseDTO>>(lista),
                Message = "Lista de matrículas obtenida exitosamente",
                Success = true
            };
        }

        public async Task<Response<MatriculaResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var matricula = await _matriculaRepo.ObtenerPorIdAsync(id);
            if (matricula is null)
                throw new NotFoundException($"La matrícula con Id {id} no existe");

            return new Response<MatriculaResponseDTO>
            {
                Data = _mapper.Map<MatriculaResponseDTO>(matricula),
                Message = "Matrícula encontrada",
                Success = true
            };
        }

        public async Task<Response<MatriculaResponseDTO>> CrearAsync(MatriculaCreateDTO entity)
        {

            //Reglas de negocio usando excepciones personaolizadas
            var estudiante = await _estudianteRepo.ObtenerPorIdAsync(entity.EstudianteId);
            if (estudiante is null)
                throw new NotFoundException($"El estudiante con Id {entity.EstudianteId} no existe");

            if (!estudiante.Estado)
                throw new BusinessRuleException("El estudiante no está activo");

            var curso = await _cursoRepo.ObtenerPorIdAsync(entity.CursoId);
            if (curso is null)
                throw new NotFoundException($"El curso con Id {entity.CursoId} no existe");

            if (!curso.Estado)
                throw new BusinessRuleException("El curso no está activo");

            var todasMatriculas = await _matriculaRepo.ObtenerTodosAsync();

            bool yaMatriculado = todasMatriculas.Any(m =>
                m.EstudianteId == entity.EstudianteId &&
                m.CursoId == entity.CursoId);

            if (yaMatriculado)
                throw new DuplicateRecordException(
                    $"El estudiante {estudiante.Nombre} ya está matriculado en el curso {curso.Nombre}");

            int matriculadosEnCurso = todasMatriculas
                .Count(m => m.CursoId == entity.CursoId);

            if (matriculadosEnCurso >= curso.CupoMaximo)
                throw new BusinessRuleException(
                    $"El curso '{curso.Nombre}' ya alcanzó su cupo máximo de {curso.CupoMaximo} estudiantes");

            // Crear la matrícula de un estudiante dentro del sistema
            var nuevaMatricula = _mapper.Map<Matricula>(entity);
            nuevaMatricula.Estado = true;
            nuevaMatricula.FechaMatricula = DateTime.Now;

            var creada = await _matriculaRepo.CrearAsync(nuevaMatricula);

            var matriculaCompleta = await _matriculaRepo.ObtenerPorIdAsync(creada.Id);

            return new Response<MatriculaResponseDTO>
            {
                Data = _mapper.Map<MatriculaResponseDTO>(matriculaCompleta),
                Message = "Matrícula registrada exitosamente",
                Success = true
            };
        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var eliminado = await _matriculaRepo.EliminarAsync(id);
            return new Response<bool>
            {
                Data = eliminado,
                Message = eliminado
                    ? "Matrícula eliminada exitosamente"
                    : "No se pudo eliminar la matrícula",
                Success = eliminado
            };
        }

    }
}