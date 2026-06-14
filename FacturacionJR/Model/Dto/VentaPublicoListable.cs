namespace FacturacionJR.Model.Dto
{
    public class VentaPublicoListable
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }

        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public required string Producto { get; set; }
        public DateTime Fecha { get; set; }
    }
}

