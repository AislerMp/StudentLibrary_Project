using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Gestion.Modelos
{
    [Table("Prestamo_Modelo")]   
    public class Prestamo_Modelo
    {
        [Key] public int id_Prestamo {  get; set; }
        [ForeignKey("Estudiante_Modelo")] public int id_Estudiante { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}
