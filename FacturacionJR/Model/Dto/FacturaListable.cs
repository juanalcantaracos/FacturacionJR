using ConceptoProductocionJR.Model.Dto;

namespace FacturacionJR.Model.Dto
{
    public class FacturaListable
	{
		public FacturaListable()
		{
		}

        public int Id { get; set; }
        public required string Folio { get; set; }
        public required string FolioFiscal { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public required string MetodoPago { get; set; }
        public required string FormaPago { get; set; }
        public required string Cliente { get; set; }
        public required string Correo { get; set; }
        public required string RFC { get; set; }
        public int? ClienteId { get; set; }
        public int? FacturaComplementoId { get; set; }
        public bool EsFacturaGlobal { get; set; }
        public bool EsSustituto { get; set; }
        public bool Cancelada { get; set; }
        public bool Pagado { get; set; }
        public bool HasPdf { get; set; }
        public bool? Depositado { get; set; }
        public byte[] Pdf { get; set; }

        public IEnumerable<ConceptoProductoListable>? ConceptoProductos { get; set; }
    }
}