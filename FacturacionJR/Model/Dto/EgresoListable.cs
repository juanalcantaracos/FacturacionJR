using ConceptoProductocionJR.Model.Dto;

namespace FacturacionJR.Model.Dto
{
    public class EgresoListable
	{
		public EgresoListable()
		{
		}

        public int Id { get; set; }
        public required string Folio { get; set; }
        public required string FolioFiscal { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public required string MetodoPago { get; set; }
        public required string FormaPago { get; set; }
        public required string Proveedor { get; set; }
        public required string RFC { get; set; }
        public byte[] Pdf { get; set; }
        public bool HasPdf { get; set; }
        public decimal NotaCredito { get; set; }

        public IEnumerable<ConceptoProductoListable>? ConceptoProductos { get; set; }
    }
}