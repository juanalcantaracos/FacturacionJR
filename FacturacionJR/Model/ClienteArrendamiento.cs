using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class ClienteArrendamiento
    {
        public int Id { get; set; }

        [StringLength(200)]
        [Required]
        public required string Nombre { get; set; }

        [StringLength(20)]
        public string? RFC { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(500)]
        public string? Notas { get; set; }

        public virtual ICollection<Lectura>? Lecturas { get; set; }
    }
}
