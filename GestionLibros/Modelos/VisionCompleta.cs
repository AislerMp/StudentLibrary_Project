using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gestion.Modelos
{
    [Table("VisionCompleta")]
    public class VisionCompleta
    {
        [Key] public int ID_LibroPrestamo { get; set; }
        public int ID_Prestamo { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime? FechaDevolucion { get; set; }
        public string Motivo { get; set; } = string.Empty;
        public string Nombre {  get; set; } = string.Empty;
        public string Carnet {  get; set; } = string.Empty;
        public string Titulo {  get; set; } = string.Empty;
        public string Autor {  get; set; } = string.Empty;
        public string ISBN {  get; set; } = string.Empty;
        public int CantidadPrestada {  get; set; }
    }
}
