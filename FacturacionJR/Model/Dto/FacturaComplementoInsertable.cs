namespace FacturacionJR.Model.Dto
{
    public class FacturaComplementoInsertable
    {
        public FacturaComplementoInsertable()
        {
        }

        public required string Folio { get; set; }
        public required string FolioFiscal { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public int ClienteId { get; set; }
        public string Facturas { get; set; }
    }
}

