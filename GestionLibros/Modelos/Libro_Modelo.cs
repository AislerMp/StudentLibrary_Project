using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion.Modelos
{
    [Table("Libro_Modelo")]
    public class Libro_Modelo
    {
        [Key] public int id_Libro {  get; set; }
        public string isBN { get; set; } = string.Empty;
        public string titulo { get; set; } = string.Empty;
        public string autor {  get; set; } = string.Empty;
        public int copiasdisponibles { get; set; }
    }
}
