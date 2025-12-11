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
    public interface IPrestamo
    {
        Task<IEnumerable<Prestamo_Modelo>> AllPrestamos();
        Task<IEnumerable<Prestamo_Modelo>> GetPrestamos(int id);
        Task<IEnumerable<RespuestaUsuario>> AddPrestamo(Prestamo_Modelo prestamo, string Gestion);
        Task<string> DeletePrestamo(int id);
    }

    public class PrestamoServicio : IPrestamo
    {
        private readonly IPrestamoRepository prestamoRepository;

        public PrestamoServicio(IPrestamoRepository prestamoRepository)
        {
            this.prestamoRepository = prestamoRepository;
        }

        public async Task<IEnumerable<Prestamo_Modelo>> AllPrestamos()
        {
            return await prestamoRepository.AllPrestamos();
        }

        public async Task<IEnumerable<Prestamo_Modelo>> GetPrestamos(int id)
        {
            return await prestamoRepository.GetPrestamo(id);
        }

        public async Task<IEnumerable<RespuestaUsuario>> AddPrestamo(
            Prestamo_Modelo prestamo,
            string Gestion
        )
        {
            if (String.IsNullOrEmpty(prestamo.Motivo))
            {
                var Mensaje = new RespuestaUsuario
                {
                    Id = -2,
                    Mensaje = "Motivo no puede quedar en blanco",
                };
                var Mensajes = new List<RespuestaUsuario>();
                Mensajes.Add(Mensaje);
                return Mensajes;
            }
            if (Gestion == "M" && (prestamo.id_Prestamo == null || prestamo.id_Prestamo <= 0))
            {
                var Mensaje = new RespuestaUsuario
                {
                    Id = -3,
                    Mensaje = "Debe de existir un ID Prestamo registrado",
                };
                var Mensajes = new List<RespuestaUsuario>();
                Mensajes.Add(Mensaje);
                return Mensajes;
            }
            if (Gestion == "M" && (prestamo.FechaDevolucion == null))
            {
                var Mensaje = new RespuestaUsuario
                {
                    Id = -4,
                    Mensaje = "La Fecha de Devolucion no puede estar en blanco",
                };
                var Mensajes = new List<RespuestaUsuario>();
                Mensajes.Add(Mensaje);
                return Mensajes;
            }

            return Gestion == "N"
                ? await prestamoRepository.AddPrestamo(prestamo)
                : await prestamoRepository.UpdatePrestamo(prestamo);
        }

        public async Task<string> DeletePrestamo(int id)
        {
            return await prestamoRepository.DeletePrestamo(id);
        }
    }
}
