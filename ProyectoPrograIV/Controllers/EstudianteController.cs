using Gestion.Controladores;
using Gestion.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace ProyectoPrograIV.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly IEstudiante estudiante;

        public EstudianteController(IEstudiante estudiante)
        {
            this.estudiante = estudiante;
        }

        [HttpGet("AllStudents")]
        public async Task<IActionResult> AllStudents()
        {
            try
            {
                var estudiantesF = await estudiante.AllStudents();

                if (estudiantesF.IsNullOrEmpty()) 
                { 
                    return NotFound(new {Message = "No hay Estudiantes existentes todavia" });
                }
                return Ok(estudiantesF);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetStudent")]
        public async Task<IActionResult> GetStudent(int id)
        {
            try
            {
                var estudiante_response = await estudiante.GetStudent(id);

                if (estudiante_response.IsNullOrEmpty())
                {
                    return NotFound(new { Message = "Estudiante no existente" });
                }

                return Ok(estudiante_response);
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddStudent")]
        public async Task<IActionResult> AddStudent([FromBody]Estudiante_Modelo estudiante)
        {
            try
            {
                if (estudiante == null)
                    return BadRequest("Datos inválidos.");
                
                var mensaje = await this.estudiante.AddStudent(estudiante);
                return Ok(new { Mensaje = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpDelete("DeleteStudent")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var mensaje = await estudiante.DeleteStudent(id);

                if (mensaje == "Estudiante no existente")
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
        [HttpPut("UpdateStudent")]
        public async Task<IActionResult> UpdateStudent([FromBody]Estudiante_Modelo estudiante)
        {
            try
            {
                return Ok(await this.estudiante.UpdateStudent(estudiante));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
