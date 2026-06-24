using InstitutoApp.Common.Exceptions;
using InstitutoApp.Common.Interfaces;
using InstitutoApp.DTOs.Curso;
using Microsoft.AspNetCore.Mvc;

namespace InstitutoApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly IGenericService<CursoResponseDTO, CursoCreateDTO, CursoUpdateDTO> _service;

        public CursosController(
            IGenericService<CursoResponseDTO, CursoCreateDTO, CursoUpdateDTO> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> ObtenerTodosAsync()
        {
            try
            {
                return Ok(await _service.ObtenerTodosAsync());
            }
            catch (Exception)
            {
                return StatusCode(500, "Error de servidor");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerPorIdAsync(int id)
        {
            try
            {
                if (id <= 0) return BadRequest("Id inválido");
                return Ok(await _service.ObtenerPorIdAsync(id));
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
        public async Task<ActionResult> CrearAsync([FromBody] CursoCreateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                return Created("Curso creado", await _service.CrearAsync(dto));
            }
            catch (DuplicateRecordException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al crear el curso");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarAsync(int id, [FromBody] CursoUpdateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                if (id != dto.Id) return BadRequest("El Id no coincide");
                return Ok(await _service.ActualizarAsync(dto));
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
                return StatusCode(500, "Error al actualizar el curso");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarAsync(int id)
        {
            try
            {
                if (id <= 0) return BadRequest("Id inválido");
                var result = await _service.EliminarAsync(id);
                return result.Success ? Ok(result) : BadRequest(result);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al eliminar el curso");
            }
        }
    }
}