using InstitutoApp.Common.Interfaces;
using InstitutoApp.Data;
using InstitutoApp.DTOs.Curso;
using InstitutoApp.DTOs.Estudiante;
using InstitutoApp.Entities;
using InstitutoApp.Repository;
using InstitutoApp.Services;
using InstitutoApp.Services.Mapping;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace InstitutoApp.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Base de datos
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"));
            });

            // AutoMapper
            services.AddAutoMapper(fg => { }, typeof(MappingProfile));

            // Repositorios
            services.AddScoped<IGenericRepository<Estudiante>, EstudianteRepository>();
            services.AddScoped<IGenericRepository<Curso>, CursoRepository>();
            services.AddScoped<IGenericRepository<Matricula>, MatriculaRepository>();

            // Servicios
            services.AddScoped<IGenericService<EstudianteResponseDTO, EstudianteCreateDTO, EstudianteUpdateDTO>, EstudianteService>();
            services.AddScoped<IGenericService<CursoResponseDTO, CursoCreateDTO, CursoUpdateDTO>, CursoService>();
            services.AddScoped<IMatriculaService, MatriculaService>();

            return services;
        }
    }
}