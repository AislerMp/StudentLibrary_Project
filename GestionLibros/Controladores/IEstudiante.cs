using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestion.ControladoresRepositories;
using Gestion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Gestion.Controladores
{
    public interface IEstudiante
    {
        Task<IEnumerable<Estudiante_Modelo>> AllStudents();
        Task<IEnumerable<Estudiante_Modelo>> GetStudent(int id);
        Task<string> AddStudent(Estudiante_Modelo estudiante);
        Task<string> DeleteStudent(int id);
        Task<string> UpdateStudent(Estudiante_Modelo estudiante);
    }
    
    public class EstudianteServicio : IEstudiante
    {

        private readonly IEstudianteRepository estudianteRepository;

        public EstudianteServicio(IEstudianteRepository estudianteRepository)
        {
            this.estudianteRepository = estudianteRepository;
        }

        public async Task<IEnumerable<Estudiante_Modelo>> AllStudents()
        {   
            return await estudianteRepository.AllStudents();
        }

        public async Task<IEnumerable<Estudiante_Modelo>> GetStudent(int id)
        {   
            if(id < 1)
            {
                IEnumerable<Estudiante_Modelo> listaVacia = Enumerable.Empty<Estudiante_Modelo>();
                return listaVacia;
            }
            return await estudianteRepository.GetStudent(id);
        }
        public async Task<string> AddStudent(Estudiante_Modelo estudiante)
        {
            if(estudiante.nombre == "")
            {
                return "El nombre no puede ser vacio";
            }
            if (estudiante.apellido == "")
            {
                return "El apellido no puede ser vacio";
            }
            if (estudiante.carnet == "")
            {
                return "El carnet no puede ser vacio";
            }
            return await estudianteRepository.AddStudent(estudiante);
        }
        public async Task<string> DeleteStudent(int id)
        {
            return await estudianteRepository.DeleteStudent(id);
        }
        public async Task<string> UpdateStudent(Estudiante_Modelo estudiante)
        {
            if(estudiante.id_Estudiante == 0)
            {
                return "El ID no puede ser 0";
            }
            if (estudiante.nombre == "")
            {
                return "El nombre no puede ser vacio";
            }
            if (estudiante.apellido == "")
            {
                return "El apellido no puede ser vacio";
            }
            if (estudiante.carnet == "")
            {
                return "El carnet no puede ser vacio";
            }
            return await estudianteRepository.UpdateStudent(estudiante);
        }
    }
}
