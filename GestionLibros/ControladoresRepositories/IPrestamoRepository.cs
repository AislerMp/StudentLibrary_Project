using Gestion.Controladores;
using Gestion.Data;
using Gestion.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion.ControladoresRepositories
{
    public interface IPrestamoRepository
    {
        Task<IEnumerable<Prestamo_Modelo>> AllPrestamos();
        Task<IEnumerable<Prestamo_Modelo>> GetPrestamo(int id);
        Task<IEnumerable<RespuestaUsuario>> AddPrestamo(Prestamo_Modelo prestamo);
        Task<IEnumerable<RespuestaUsuario>> UpdatePrestamo(Prestamo_Modelo prestamo);
        Task<string> DeletePrestamo(int id);
    }

    public class PrestamoRepository : IPrestamoRepository
    {
        private readonly MyDBContext dbContext;
        public PrestamoRepository(MyDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Prestamo_Modelo>> AllPrestamos()
        {
            return await dbContext.Prestamos.ToListAsync();
        }

        public async Task<IEnumerable<Prestamo_Modelo>> GetPrestamo(int id)
        {
            var prestamos = await dbContext.Prestamos.ToListAsync();
            var prestamo = prestamos.Where(x => x.id_Prestamo == id).ToList();
            return prestamo;
        }

        public async Task<IEnumerable<RespuestaUsuario>> AddPrestamo(Prestamo_Modelo prestamo)
        {
            var IDEstudiante = new SqlParameter("@ID_Estudiante", prestamo.id_Estudiante);
            var FechaPrestamo = new SqlParameter("@FechaPrestamo", prestamo.FechaPrestamo);
            var Motivo = new SqlParameter("@Motivo", prestamo.Motivo);
            var Gestion = new SqlParameter("@Gestion", "N");

            return await dbContext.RespuestaUsuarios
                .FromSqlRaw("EXEC SP_NuevoPrestamo @ID_Estudiante = {0}, @FechaPrestamo = {1}, @Motivo = {2}, @Gestion = {3}",
                    IDEstudiante, FechaPrestamo, Motivo, Gestion)
                .ToListAsync();
        }
        public async Task<IEnumerable<RespuestaUsuario>> UpdatePrestamo(Prestamo_Modelo prestamo)
        {
            var IDPrestamo = new SqlParameter("@ID_Prestamo", prestamo.id_Prestamo);
            var FechaDevolucion = new SqlParameter("@FechaDevolucion", prestamo.FechaDevolucion);
            var Gestion = new SqlParameter("@Gestion", "M");

            return await dbContext.RespuestaUsuarios
                .FromSqlRaw("Exec SP_NuevoPrestamo @ID_Prestamo = {0}, @FechaDevolucion = {1}, @Gestion = {2}",
                    IDPrestamo, FechaDevolucion, Gestion)
                .ToListAsync();
        }

        public async Task<string> DeletePrestamo(int id)
        {
            var resultado = await dbContext
                   .Database
                   .SqlQueryRaw<string>(
                      "EXEC SP_BorrarPrestamo @ID_Prestamo = {0}",
                      id)
                   .ToListAsync();
            var mensaje = resultado.FirstOrDefault() ?? "Ha habido un Error Inesperado";
            
            return mensaje;
        }

    }
}