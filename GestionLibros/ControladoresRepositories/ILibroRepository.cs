using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestion.Data;
using Gestion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Gestion.ControladoresRepositories
{
    public interface ILibroRepository
    {
        Task<IEnumerable<Libro_Modelo>> AllBooks();
        Task<IEnumerable<Libro_Modelo>> GetBook(string ISBN);
        Task<string> AddBook(Libro_Modelo libro);
        Task<string> DeleteBook(int id);
        Task<string> UpdateBook(Libro_Modelo libro);
    }

    public class LibroRepository : ILibroRepository
    {
        private readonly MyDBContext dbContext;
        public LibroRepository(MyDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Libro_Modelo>> AllBooks()
        {
            return await dbContext.Libros.ToListAsync();
        }

        public async Task<IEnumerable<Libro_Modelo>> GetBook(string ISBN)
        {
            var libros = await dbContext.Libros.ToListAsync();
            var libro = libros.Where(x => x.isBN == ISBN).ToList();
            return libro;
        }

        public async Task<string> AddBook(Libro_Modelo libro)
        {
            
            var resultado = await dbContext.Database.SqlQueryRaw<string>(
            "EXEC SP_AgregarLibro @ISBN = {0},@Titulo = {1},@Autor = {2}, @CopiasDisponibles = {3}",
                libro.isBN,
                libro.titulo,
                libro.autor,
                libro.copiasdisponibles)
                .ToListAsync();
            var mensaje = resultado.FirstOrDefault() ?? "Error al agreagar el libro";
            return mensaje;
            
        }

        public async Task<string> DeleteBook(int id)
        {

            var resultado = await dbContext.Database.SqlQueryRaw<string>(
                    "EXEC SP_BorrarLibro @ID_Libro = {0}",
                    id).ToListAsync();
            var mensaje = resultado.FirstOrDefault();
            return mensaje ?? "Error inesperado al borrar el libro.";
        }

        public async Task<string> UpdateBook(Libro_Modelo libro)
        {
            dbContext.Libros.Update(libro);
            await dbContext.SaveChangesAsync();
            return "Libro Actualizado Correctamente";
        }
    }
}
