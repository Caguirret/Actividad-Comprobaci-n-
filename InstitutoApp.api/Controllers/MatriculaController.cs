using InstitutoApp.Common.Exceptions;
using InstitutoApp.Common.Interfaces;
using InstitutoApp.DTOs.Matricula;
using Microsoft.AspNetCore.Mvc;

namespace InstitutoApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculasController : ControllerBase
    {
        private readonly IMatriculaService _service;

        public MatriculasController(IMatriculaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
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
        public async Task<ActionResult> ObtenerPorId(int id)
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
        public async Task<ActionResult> CreateAsync([FromBody] MatriculaCreateDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                return Created("Matrícula registrada", await _service.CrearAsync(dto));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DuplicateRecordException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (BusinessRuleException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error al registrar la matrícula");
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
                return StatusCode(500, "Error al eliminar la matrícula");
            }
        }

    }
}