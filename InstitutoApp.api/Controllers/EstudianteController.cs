using InstitutoApp.Common.Exceptions;
using InstitutoApp.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using InstitutoApp.DTOs;
using InstitutoApp.Common.Exceptions;
using InstitutoApp.DTOs.Estudiante;
using Microsoft.AspNetCore.Mvc;

namespace InstitutoApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly IGenericService<EstudianteResponseDTO, EstudianteCreateDTO, EstudianteUpdateDTO> _service;

        public EstudiantesController(
            IGenericService<EstudianteResponseDTO, EstudianteCreateDTO, EstudianteUpdateDTO> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll()
        {
            try
            {
                var result = await _service.ObtenerTodosAsync();
                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error de servidor, contacte al administrador");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(int id)
        {
            try
            {
                if (id <= 0) return BadRequest("Id inválido");
                var result = await _service.ObtenerPorIdAsync(id);
                return Ok(result);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error de servidor");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] EstudianteCreateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.CrearAsync(dto);
                return Created("Estudiante creado", result);
            }
            catch (DuplicateRecordException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al crear el estudiante");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] EstudianteUpdateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                if (id != dto.Id) return BadRequest("El Id de la URL no coincide con el del cuerpo");
                var result = await _service.ActualizarAsync(dto);
                return Ok(result);
            }
            catch (DuplicateRecordException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al actualizar el estudiante");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0) return BadRequest("Id inválido");
                var result = await _service.EliminarAsync(id);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al eliminar el estudiante");
            }
        }
    }
}