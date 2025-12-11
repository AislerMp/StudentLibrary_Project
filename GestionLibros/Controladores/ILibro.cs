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
    public interface ILibro
    {
        Task<IEnumerable<Libro_Modelo>> AllBooks();
        Task<IEnumerable<Libro_Modelo>> GetBook(string ISBN);
        Task<string> AddBook(Libro_Modelo libro);
        Task<string> DeleteBook(int id);
        Task<string> UpdateBook(Libro_Modelo libro);
    }

    public class LibroServicio : ILibro
    {
        private readonly ILibroRepository libroRepository;

        public LibroServicio(ILibroRepository libroRepository)
        {
            this.libroRepository = libroRepository;
        }

        public async Task<IEnumerable<Libro_Modelo>> AllBooks()
        {
            return await libroRepository.AllBooks();
        }

        public async Task<IEnumerable<Libro_Modelo>> GetBook(string ISBN)
        {
            if (ISBN == ""){
                IEnumerable<Libro_Modelo> listaVacia = Enumerable.Empty<Libro_Modelo>();
                return listaVacia;
            }
            return await libroRepository.GetBook(ISBN);
        }

        public async Task<string> AddBook(Libro_Modelo libro)
        {
            if (libro.isBN == "")
            {
                return "El isBN no puede ser vacio";
            }
            if (libro.titulo == "")
            {
                return "El titulo no puede ser vacio";
            }
            if (libro.autor == "")
            {
                return "El autor no puede ser vacio";
            }
            if (libro.copiasdisponibles == 0)
            {
                return "No puedes agregar 0 copias";
            }

            return await libroRepository.AddBook(libro);
        }

        public async Task<string> DeleteBook(int id)
        {
            return await libroRepository.DeleteBook(id);
        }

        public async Task<string> UpdateBook(Libro_Modelo libro)
        {
            if (libro.isBN == "")
            {
                return "El isBN no puede ser vacio";
            }
            if (libro.titulo == "")
            {
                return "El titulo no puede ser vacio";
            }
            if (libro.autor == "")
            {
                return "El autor no puede ser vacio";
            }
            if (libro.copiasdisponibles == 0)
            {
                return "No puedes agregar 0 copias";
            }

            return await libroRepository.UpdateBook(libro);
        }
    }
}
