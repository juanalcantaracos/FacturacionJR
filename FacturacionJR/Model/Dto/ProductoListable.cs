namespace FacturacionJR.Model.Dto
{
    public class ProductoListable
    {
        public int Id { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}

