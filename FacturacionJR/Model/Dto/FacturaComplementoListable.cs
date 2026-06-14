namespace FacturacionJR.Model.Dto
{
    public class FacturaComplementoListable
    {
		public FacturaComplementoListable()
		{
		}

        public int Id { get; set; }
        public required string Folio { get; set; }
        public required string FolioFiscal { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public bool Cancelada { get; set; }
        public string Cliente { get; set; }
        public string Facturas { get; set; }
        public byte[] Pdf { get; set; }
        public bool HasPdf { get; set; }
    }
}