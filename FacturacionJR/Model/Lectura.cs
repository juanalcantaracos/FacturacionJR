using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class Lectura
    {
        public int Id { get; set; }

        [Required]
        public int ClienteId { get; set; }
        public virtual ClienteArrendamiento? Cliente { get; set; }

        [Required]
        [StringLength(200)]
        public string ClienteNombre { get; set; } = string.Empty;

        [Required]
        public int Anio { get; set; }

        [Required]
        public int Mes { get; set; }

        public decimal Valor { get; set; }

        [Required]
        public DateTime Fecha { get; set; }
    }
}
