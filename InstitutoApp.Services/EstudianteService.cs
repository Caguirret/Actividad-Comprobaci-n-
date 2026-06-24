using InstitutoApp.DTOs.Estudiante;
using InstitutoApp.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using InstitutoApp.Common.Response;
using InstitutoApp.Common.Exceptions;
using System.Reflection.Metadata;
using InstitutoApp.Common.Interfaces;

namespace InstitutoApp.Services
{
    public class EstudianteService : IGenericService<
        EstudianteResponseDTO,
        EstudianteCreateDTO,
        EstudianteUpdateDTO>
    {
        private readonly IGenericRepository<Estudiante> _estudianteRepo;
        private readonly IMapper _mappper;

        public EstudianteService(IGenericRepository<Estudiante> estudianteRepo, IMapper mapper)
        {
            _estudianteRepo = estudianteRepo;
            _mappper = mapper;
        }

        public async Task<Response<List<EstudianteResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _estudianteRepo.ObtenerTodosAsync();
            return new Response<List<EstudianteResponseDTO>>
            {
                Data = _mappper.Map<List<EstudianteResponseDTO>>(lista),
                Message = "Lista de estudiantes obtenida con exito!.",
                Success = true
            };
        }

        public async Task<Response<EstudianteResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var estudiante = await _estudianteRepo.ObtenerPorIdAsync(id);
            if (estudiante == null)
                throw new NotFoundException($"El estudiante con el Id {id} no existe en el sistema");

            return new Response<EstudianteResponseDTO>
            {
                Data = _mappper.Map<EstudianteResponseDTO>(estudiante),
                Message = "Estudiante encontrado",
                Success = true
            };
        }

        public async Task<Response<EstudianteResponseDTO>> CrearAsync(EstudianteCreateDTO entity)
        {
            var todos = await _estudianteRepo.ObtenerTodosAsync();

            //Regla de validaciones dentro del atributo cedula unica
            if (todos.Any(e => e.Cedula == entity.Cedula))
                throw new DuplicateRecordException($"Ya existe un estudiante con la cedula {entity.Cedula}");

            if (todos.Any(e => e.CorreoElectronico.ToLower() == entity.CorreoElectronico.ToLower()))
                throw new DuplicateRecordException($"Ya existe un estudiante con el correo {entity.CorreoElectronico} registrado");

            var nuevoEstudiante = _mappper.Map<Estudiante>(entity);
            nuevoEstudiante.Estado = true;
            nuevoEstudiante.FechaCreacion = DateTime.Now;

            var creado = await _estudianteRepo.CrearAsync(nuevoEstudiante);

            return new Response<EstudianteResponseDTO>
            {
                Data = _mappper.Map<EstudianteResponseDTO>(creado),
                Message = "Estudiante creado existosamente",
                Success = true
            };
        }

        public async Task<Response<EstudianteResponseDTO>> ActualizarAsync(EstudianteUpdateDTO entity)
        {
            var todos = await _estudianteRepo.ObtenerTodosAsync();

            //Validar que existe una unica cedula 
            if (todos.Any(e => e.Cedula == entity.Cedula && e.Id != entity.Id))
                throw new DuplicateRecordException($"Ya existe otro estudiante con el numero de cedula {entity.Cedula} ");

            if (todos.Any(e => e.CorreoElectronico.ToLower() == entity.CorreoElectronico.ToLower() && e.Id != entity.Id))
                throw new DuplicateRecordException($"Ya existe un estudiante un estudiante con el correo {entity.CorreoElectronico}");

            var estudianteActualizar = _mappper.Map<Estudiante>(entity);
            estudianteActualizar.Estado = true;
            estudianteActualizar.FechaCreacion = DateTime.Now;

            var actualizado = await _estudianteRepo.ActualizarAsync(estudianteActualizar);

            return new Response<EstudianteResponseDTO>
            {
                Data = _mappper.Map<EstudianteResponseDTO>(actualizado),
                Message = "Estudiante actualizado existosamente",
                Success = true
            };

        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var eliminado = await _estudianteRepo.EliminarAsync(id);
            return new Response<bool>
            {
                Data = eliminado,
                Message = eliminado ? "Estudiante eliminado existosamente " : "No se pudo eliminar al estudiante",
                Success = eliminado
            };
        }

    }
}

