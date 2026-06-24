using AutoMapper;
using InstitutoApp.DTOs.Curso;
using InstitutoApp.DTOs.Estudiante;
using InstitutoApp.DTOs.Matricula;
using InstitutoApp.Entities;

namespace InstitutoApp.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Estudiante
            CreateMap<EstudianteCreateDTO, Estudiante>();
            CreateMap<EstudianteUpdateDTO, Estudiante>();
            CreateMap<Estudiante, EstudianteResponseDTO>();

            // Curso
            CreateMap<CursoCreateDTO, Curso>();
            CreateMap<CursoUpdateDTO, Curso>();
            CreateMap<Curso, CursoResponseDTO>();

            //Relacion entre las entities dentro del sistema
            CreateMap<MatriculaCreateDTO, Matricula>();
            CreateMap<Matricula, MatriculaResponseDTO>()
                .ForMember(dest => dest.NombreEstudiante,
                    opt => opt.MapFrom(src =>
                        src.Estudiante != null
                        ? $"{src.Estudiante.Nombre} {src.Estudiante.PrimerApellido}"
                        : null))
                .ForMember(dest => dest.CedulaEstudiante,
                    opt => opt.MapFrom(src =>
                        src.Estudiante != null ? src.Estudiante.Cedula : null))
                .ForMember(dest => dest.NombreCurso,
                    opt => opt.MapFrom(src =>
                        src.Curso != null ? src.Curso.Nombre : null));
        }
    }
}