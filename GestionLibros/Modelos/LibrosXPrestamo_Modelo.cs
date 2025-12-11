using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion.Modelos
{
    [Table("LibrosXPrestamo_Modelo")]
    public class LibrosXPrestamo_Modelo
    {
        [Key] public int id_LibroPrestamo { get; set; }
        [ForeignKey("Prestamo_Modelo")] public int id_Prestamo { set; get; }
        [ForeignKey("Libro_Modelo")] public int id_Libro { set; get; }
        public int cantidadPrestada { set; get; }
    }
}
