namespace FacturacionJR.Model.Dto
{
    public class VentaPublicoConsultable
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public decimal Precio { get; set; }

        public decimal Cantidad { get; set; }
    }
}

