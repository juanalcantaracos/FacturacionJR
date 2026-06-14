using ConceptoProductocionJR.Model.Dto;

namespace FacturacionJR.Model.Dto
{
    public class FacturaInsertable
    {
        public FacturaInsertable()
        {
        }

        public required string Folio { get; set; }
        public required string FolioFiscal { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public required string MetodoPago { get; set; }
        public required string FormaPago { get; set; }
        public required string Cliente { get; set; }
        public bool EsFacturaGlobal { get; set; }
        public bool EsSustituto { get; set; }

        public ICollection<ConceptoProductoListable>? ConceptoProductos { get; set; }
    }
}

