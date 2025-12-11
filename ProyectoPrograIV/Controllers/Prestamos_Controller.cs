using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Gestion.Controladores;
using Gestion.ControladoresRepositories;
using Gestion.Modelos;
using Microsoft.IdentityModel.Tokens;


namespace ProyectoPrograIV.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Prestamos_Controller : ControllerBase
    {
        private readonly IPrestamo Iprestamo;

        public Prestamos_Controller(IPrestamo prestamo)
        {
            this.Iprestamo = prestamo;
        }

        [HttpGet("AllPrestamos")]
        public async Task<IActionResult> AllPrestamos()
        {
            try
            {
                var prestamoP = await Iprestamo.AllPrestamos();

                if(prestamoP.IsNullOrEmpty())
                {
                    return NotFound(new { Mensaje = "No hay prestamos existentes" });
                }
                return Ok(prestamoP);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetPrestamos")]
        public async Task<IActionResult> GetPrestamos(int id)
        {
            try
            {
                var prestamo = await Iprestamo.GetPrestamos(id);
                if (prestamo.IsNullOrEmpty())
                {
                    return NotFound(new { Message = "Prestamo no encontrado" });
                }
                return Ok(prestamo);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddPrestamo")]
        public async Task<IActionResult> AddPrestamo([FromBody] Prestamo_Modelo prestamo, string Gestion)
        {
            try
            {
                var mensaje = await Iprestamo.AddPrestamo(prestamo, Gestion);
                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("DeletePrestamo")]
        public async Task<IActionResult> DeletePrestamo(int id)
        {
            try
            {
                var mensaje = await Iprestamo.DeletePrestamo(id);

                if(mensaje == "Prestamo no existente")
                {
                    return NotFound(new { Mensaje = mensaje });
                }

                return Ok(new { Mensaje = mensaje });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
