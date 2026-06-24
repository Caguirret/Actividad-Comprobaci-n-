using AutoMapper;
using InstitutoApp.Common.Exceptions;
using InstitutoApp.Common.Interfaces;
using InstitutoApp.Common.Response;
using InstitutoApp.DTOs.Curso;
using InstitutoApp.Entities;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace InstitutoApp.Services
{
    public class CursoService : IGenericService<
        CursoResponseDTO,
        CursoCreateDTO,
        CursoUpdateDTO>
    {

        private readonly IGenericRepository<Curso> _cursoRepo;
        private readonly IMapper _mapper;

        public CursoService(IGenericRepository<Curso> cursoRepo, IMapper mapper)
        {
            _cursoRepo = cursoRepo;
            _mapper = mapper;
        }

        public async Task<Response<List<CursoResponseDTO>>> ObtenerTodosAsync()
        {
            var lista = await _cursoRepo.ObtenerTodosAsync();
            return new Response<List<CursoResponseDTO>>
            {
                Data = _mapper.Map<List<CursoResponseDTO>>(lista),
                Message = "Lista de cursos obtenidas con exito!, Deseas Matricular alguno?",
                Success = true
            };
        }

        public async Task<Response<CursoResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var curso = await _cursoRepo.ObtenerPorIdAsync(id);
            if (curso is null)
                throw new NotFoundException($"El curso con el Id {id} no existe");

            return new Response<CursoResponseDTO>
            {
                Data = _mapper.Map<CursoResponseDTO>(curso),
                Message = "Curso encontrado",
                Success = true
            };
        }

        public async Task<Response<CursoResponseDTO>> CrearAsync(CursoCreateDTO entity)
        {
            //Nombre obligatorio y unico
            var todos = await _cursoRepo.ObtenerTodosAsync();

            if (todos.Any(c => c.Nombre.ToLower() == entity.Nombre.ToLower()))
                throw new DuplicateRecordException($"Ya existe un curso con el nombre {entity.Nombre} ");

            //Los cupos deben ser mayores a 0
            var nuevoCurso = _mapper.Map<Curso>(entity);
            nuevoCurso.Estado = true;
            nuevoCurso.FechaCreacion = DateTime.Now;

            var creado = await _cursoRepo.CrearAsync(nuevoCurso);

            return new Response<CursoResponseDTO>
            {
                Data = _mapper.Map<CursoResponseDTO>(creado),
                Message = "Curso creado con exito",
                Success = true
            };
        }


        public async Task<Response<CursoResponseDTO>> ActualizarAsync(CursoUpdateDTO entity)
        {
            var todos = await _cursoRepo.ObtenerTodosAsync();

            if (todos.Any(c => c.Nombre.ToLower() == entity.Nombre.ToLower() && c.Id != entity.Id))
                throw new DuplicateRecordException($"Ya existe otro curso con el nombre {entity.Nombre}");

            var cursoActualizar = _mapper.Map<Curso>(entity);
            cursoActualizar.Estado = true;
            cursoActualizar.FechaCreacion = DateTime.Now;

            var actualizado = await _cursoRepo.ActualizarAsync(cursoActualizar);

            return new Response<CursoResponseDTO>
            {
                Data = _mapper.Map<CursoResponseDTO>(actualizado),
                Message = "Curso actualizado exitosamente",
                Success = true
            };
        }


        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var eliminado = await _cursoRepo.EliminarAsync(id);
            return new Response<bool>
            {
                Data = eliminado,
                Message = eliminado ? "Curso eliminado existosamente" : "Error! No se pudo eliminar el curso",
                Success = eliminado
            };
        }


    }
}
