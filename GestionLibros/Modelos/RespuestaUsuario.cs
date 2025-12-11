using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion.Modelos
{
    public class RespuestaUsuario
    {
        [Key] public int Id { get; set; }
        public string Mensaje { get; set; } = string.Empty;

    }
}
