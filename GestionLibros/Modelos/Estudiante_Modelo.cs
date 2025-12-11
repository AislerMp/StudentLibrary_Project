using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion.Modelos
{
    [Table("Estudiante_Modelo")]
    public class Estudiante_Modelo
    {
        [Key] public int id_Estudiante {  get; set; }
        public string carnet {  get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string apellido { get; set; } = string.Empty;
    }
}
