using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class Cliente
    {
        public int Id { get; set; }

        [StringLength(200)]
        [Required]
        public required string Nombre { get; set; }

        [Required]
        [StringLength(10)]
        public required string CodigoPostal { get; set; }

        public int RegimenFiscal { get; set; }
        public required string FormaPago { get; set; }
        public int MetodoPago { get; set; }

		[Required]
        [StringLength(20)]
        public required string RFC { get; set; }

		[Required]
        [StringLength(100)]
        public required string Email { get; set; }

        [StringLength(100)]
        public string? Email2 { get; set; }

        [StringLength(100)]
        public string? Email3 { get; set; }

        public virtual ICollection<FacturaComplemento>? FacturasComplemento { get; set; }
    }
}

