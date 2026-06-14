using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class Factura
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public required string Folio { get; set; }

        [Required]
        [StringLength(200)]
        public required string FolioFiscal { get; set; }

        [StringLength(200)]
        public required string FormaPago { get; set; }

        [StringLength(200)]
        public required string MetodoPago { get; set; }

        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public decimal? NotaCredito { get; set; }
        public bool Cancelada { get; set; }
        public bool EsFacturaGlobal { get; set; }
        public bool EsSustituto { get; set; }
        public bool Pagado { get; set; }
        public bool? Depositado { get; set; }
        public bool EsEgreso { get; set; }

        public byte[]? Pdf { get; set; }

        public virtual ICollection<ConceptoProducto>? Conceptos { get; set; }

        public int? ClienteId { get; set; }
        public virtual Cliente? Cliente { get; set; }

        [StringLength(200)]
        public string? Proveedor { get; set; }

        [StringLength(20)]
        public string? RFC { get; set; }
    }
}