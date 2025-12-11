using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestion.Controladores;
using Gestion.Data;
using Gestion.Modelos;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Gestion.ControladoresRepositories
{
    public interface ILibrosXPrestamoRepository
    {
        Task<IEnumerable<LibrosXPrestamo_Modelo>> AllLibrosxPrestamos();
        Task<(int Resultado, string Mensaje)> AddLibrosXPrestamos(LibrosXPrestamo_Modelo librosXPrestamo);
        Task<IEnumerable<VisionCompleta>> consultarInformacionPrestamo(string carnet);
        Task<IEnumerable<VisionCompleta>> AllDatos();
        Task<string> DeleteLibroXPrestamo(int ID);
    }

    public class LibroxPrestamoRepository : ILibrosXPrestamoRepository
    {
        private readonly MyDBContext dbContext;

        public LibroxPrestamoRepository(MyDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<LibrosXPrestamo_Modelo>> AllLibrosxPrestamos()
        {
            return await dbContext.librosXPrestamos.ToListAsync();
        }

        public async Task<(int Resultado, string Mensaje)> AddLibrosXPrestamos(LibrosXPrestamo_Modelo librosXPrestamo)
        {
            var resultadoParam = new SqlParameter("@Resultado", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            var mensajeParam = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 100)
            {
                Direction = ParameterDirection.Output
            };

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC SP_NuevoLibroxPrestamo @ID_Prestamo, @ID_Libro, @CantidadPrestada, @Resultado OUTPUT, @Mensaje OUTPUT",
                new SqlParameter("@ID_Prestamo", librosXPrestamo.id_Prestamo),
                new SqlParameter("@ID_Libro", librosXPrestamo.id_Libro),
                new SqlParameter("@CantidadPrestada", librosXPrestamo.cantidadPrestada),
                resultadoParam,
                mensajeParam
            );

            int resultado = (int)resultadoParam.Value;
            string mensaje = (string)mensajeParam.Value;

            return (resultado, mensaje);
        }

        public async Task<string> DeleteLibroXPrestamo(int ID)
        {
            var resultado = await dbContext
                .Database
                .SqlQueryRaw<string>(
                "EXEC SP_BorrarLibroXPrestamo @ID_LibroPrestamo = {0}",
                ID
                ).ToListAsync();

            var mensaje = resultado.FirstOrDefault() ?? "Error inesperado";
            return mensaje;
        }

        public async Task<IEnumerable<VisionCompleta>> AllDatos()
        {
            return await dbContext.visionCompleta.ToListAsync();
        }

        public async Task<IEnumerable<VisionCompleta>> consultarInformacionPrestamo(string carnet)
        {
            var Carnet = new SqlParameter("@Carnet", carnet);

            var resultados = await dbContext.visionCompleta
                .FromSqlRaw("EXEC SP_BuscarEstudianteXPrestamo @Carnet", Carnet)
                .ToListAsync();

            return resultados;
        }
    }
}
