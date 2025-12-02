using System.ComponentModel.DataAnnotations;

namespace GestionEmpleados_Razor.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
        [Required]
        public string Puesto { get; set; }
        public DateTime FechaIngreso { get; set; } = DateTime.Now;
        [Required]
        public decimal Salario { get; set; }
        public bool Activo { get; set; } = true;
    }
}
