using Gestion.Controladores;
using Gestion.ControladoresRepositories;
using Gestion.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ProyectoPrograIV.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosXPrestamosController : ControllerBase
    {
        private readonly ILibrosXPrestamo librosxPrestamos;
        public LibrosXPrestamosController(ILibrosXPrestamo librosxPrestamos)
        {
            this.librosxPrestamos = librosxPrestamos;
        }

        [HttpGet("AllLibrosxPrestamos")]
        public async Task<IActionResult> AllLibrosxPrestamos()
        {
            try
            {
                var librosxPrestamos = await this.librosxPrestamos.AllLibrosxPrestamos();

                if (librosxPrestamos.IsNullOrEmpty())
                {
                    return NotFound(new {Message = "PrestamosxLibros No encontrados"});
                }

                return Ok(librosxPrestamos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddLibrosXPrestamos")]
        public async Task<IActionResult> AddLibrosXPrestamos([FromBody] LibrosXPrestamo_Modelo librosXPrestamo)
        {
            try
            {
                if (librosXPrestamo == null)
                    return BadRequest("Datos inválidos.");

                var (resultado, mensaje) = await librosxPrestamos.AddLibrosXPrestamos(librosXPrestamo);

                if (resultado == 1)
                {
                    return Ok(new { mensaje });
                }
                if (resultado == -1)
                {
                    return NotFound(new { mensaje });
                }
                else
                {
                    return BadRequest(new { mensaje });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpDelete("DeleteLibroXPrestamo")]
        public async Task<IActionResult> DeleteLibroXPrestamo(int id)
        {
            try
            {
                var mensaje = await librosxPrestamos.DeleteLibroXPrestamo(id);

                if (mensaje == "Prestamo no existente")
                {
                    return NotFound(new { Message = mensaje });
                }

                return Ok(new { Message = "Estudiante eliminado correctamente" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("AllDatos")]
        public async Task<IActionResult> AllDatos()
        {
            try
            {
                var alldates = await librosxPrestamos.AllDatos();

                if (alldates.IsNullOrEmpty())
                {
                    return NotFound(new { Message = "No hay Datos para visualizar" } );
                }
                return Ok(alldates);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("consultarInformacionPrestamo")]
        public async Task<IActionResult> consultarInformacionPrestamo(string carnet)
        {
            try
            {
                var resultados = await librosxPrestamos.consultarInformacionPrestamo(carnet);

                if (resultados.IsNullOrEmpty())
                {
                    return NotFound(new { mensaje = "No se encontraron préstamos para el estudiante con este carnet" });
                }

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.InnerException?.Message ?? ex.Message}");
            }
        }
    }
}
