using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestion.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Gestion.Data;
using Microsoft.IdentityModel.Tokens;

namespace Gestion.ControladoresRepositories
{
    public interface IEstudianteRepository
    {
        Task<IEnumerable<Estudiante_Modelo>> AllStudents();
        Task<IEnumerable<Estudiante_Modelo>> GetStudent(int id);
        Task<string> AddStudent(Estudiante_Modelo estudiante);
        Task<string> DeleteStudent(int id);
        Task<string> UpdateStudent(Estudiante_Modelo estudiante);
    }

    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly MyDBContext dbContext;
        public EstudianteRepository(MyDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Estudiante_Modelo>> AllStudents()
        {
            return await dbContext.Estudiantes.ToListAsync();
        }

        public async Task<IEnumerable<Estudiante_Modelo>> GetStudent(int id)
        {
            var estudiantes = await dbContext.Estudiantes.ToListAsync();
            var estudiante = estudiantes.Where(x => x.id_Estudiante == id).ToList();
            return estudiante;
        }

        public async Task<string> AddStudent(Estudiante_Modelo estudiante)
        {

            var resultado = await dbContext
            .Database
            .SqlQueryRaw<string>(
                "EXEC SP_NuevoEstudiante @Carnet = {0}, @nombreEst = {1}, @Apellido = {2}",
                estudiante.carnet,
                estudiante.nombre,
                estudiante.apellido)
            .ToListAsync();

            var mensaje = resultado.FirstOrDefault() ?? "Error inesperado";
            return mensaje;
        }

        public async Task<string> DeleteStudent(int id)
        {
            var resultado = await dbContext
                .Database
                .SqlQueryRaw<string>(
                "EXEC SP_BorrarEstudiante @id = {0}",
                id).ToListAsync();

            var mensaje = resultado.FirstOrDefault() ?? "Error inesperado";
            return mensaje;
        }

        public async Task<string> UpdateStudent(Estudiante_Modelo estudiante)
        {
            dbContext.Estudiantes.Update(estudiante);
            await dbContext.SaveChangesAsync();
            return "Usuario Actualizado Exitosamente";
        }
    }
}
