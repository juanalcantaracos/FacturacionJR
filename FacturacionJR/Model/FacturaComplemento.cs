using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class FacturaComplemento
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public virtual Cliente? Cliente { get; set; }

        [Required]
        [StringLength(10)]
		public required string Folio { get; set; }

		[Required]
        [StringLength(200)]
		public required string FolioFiscal { get; set; }

		public DateTime Fecha { get; set; }
		public decimal Importe { get; set; }
		public bool Cancelada { get; set; }

        public byte[]? Pdf { get; set; }

        public string? Facturas { get; set; }
	}
}

