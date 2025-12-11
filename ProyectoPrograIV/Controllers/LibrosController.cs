using Microsoft.AspNetCore.Mvc;
using Gestion.Controladores;
using Gestion.Modelos;
using Microsoft.IdentityModel.Tokens;

namespace ProyectoPrograIV.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ILibro iLibro;

        public LibrosController(ILibro iLibro)
        {
            this.iLibro = iLibro;
        }

        [HttpGet("AllBooks")]
        public async Task<IActionResult> AllBooks()
        {
            try
            {
                var libro = await iLibro.AllBooks();
                if (libro.IsNullOrEmpty())
                {
                    return NotFound(new { Message = "No hay Libros existentes todavia" });
                }
                return Ok(libro);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetBook")]
        public async Task<IActionResult> GetBook(string ISBN)
        {
            try
            {
                var libro_response = await iLibro.GetBook(ISBN);
                if (libro_response.IsNullOrEmpty())
                {
                    return NotFound(new { Message = "Libro no encontrado" });
                }
                return Ok(libro_response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook([FromBody] Libro_Modelo libro)
        {
            try
            {
                if (libro == null)
                {
                    return BadRequest("Datos inválidos.");
                }

                var mensaje = await iLibro.AddBook(libro);
                return Ok(new { Mensaje = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpDelete("DeleteBook")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            try
            {
                var mensaje = await iLibro.DeleteBook(id);
                if (mensaje == "El libro especificado no existe.")
                {
                    return NotFound(new {Message = mensaje});
                }

                return Ok(new { Message = mensaje });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("UpdateBook")]
        public async Task<IActionResult> UpdateBook(Libro_Modelo libro)
        {
            try
            {
                if(libro == null)
                {
                    return BadRequest("Hubo un error");
                }

                return Ok(await iLibro.UpdateBook(libro));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
