namespace FacturacionJR.Model
{
    public class ProductoFactura
	{
		public int Id { get; set; }
		public decimal Cantidad { get; set; }
        public DateTime Fecha { get; set; }
		public decimal Precio { get; set; }

		public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
	}
}

