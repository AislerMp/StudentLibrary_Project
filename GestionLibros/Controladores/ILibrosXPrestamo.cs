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
    public interface ILibrosXPrestamo
    {
        Task<IEnumerable<LibrosXPrestamo_Modelo>> AllLibrosxPrestamos();
        Task<(int Resultado, string Mensaje)> AddLibrosXPrestamos(LibrosXPrestamo_Modelo librosXPrestamo);
        Task<IEnumerable<VisionCompleta>> consultarInformacionPrestamo(string carnet);
        Task<IEnumerable<VisionCompleta>> AllDatos();
        Task<string> DeleteLibroXPrestamo(int ID);
    }

    public class LibrosXPrestamoServicio : ILibrosXPrestamo
    {
        private readonly ILibrosXPrestamoRepository librosXPrestamoRepository;

        public LibrosXPrestamoServicio(ILibrosXPrestamoRepository librosXPrestamoRepository)
        {
            this.librosXPrestamoRepository = librosXPrestamoRepository;
        }

        public async Task<IEnumerable<LibrosXPrestamo_Modelo>> AllLibrosxPrestamos()
        {
            return await librosXPrestamoRepository.AllLibrosxPrestamos();
        }

        public async Task<(int Resultado, string Mensaje)> AddLibrosXPrestamos(LibrosXPrestamo_Modelo librosXPrestamo)
        {
            if(librosXPrestamo.cantidadPrestada < 1)
            {
                var mensaje = "La cantidad de libros prestada no puede ser 0, minimo 1";
                var resultado = -1;
                return (resultado, mensaje);
            }

            return await librosXPrestamoRepository.AddLibrosXPrestamos(librosXPrestamo);
        }

        public async Task<IEnumerable<VisionCompleta>> consultarInformacionPrestamo(string carnet)
        {
            if(carnet == "" || carnet == null)
            {
                IEnumerable<VisionCompleta> listaVacia = Enumerable.Empty<VisionCompleta>();
                return listaVacia;
            }
            return await librosXPrestamoRepository.consultarInformacionPrestamo(carnet);
        }

        public async Task<IEnumerable<VisionCompleta>> AllDatos()
        {
            return await librosXPrestamoRepository.AllDatos();
        }
        public async Task<string> DeleteLibroXPrestamo(int ID)
        {
            return await librosXPrestamoRepository.DeleteLibroXPrestamo(ID);
        }
    }
}
