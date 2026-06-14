namespace FacturacionJR.Model.Dto
{
    public class ProductoConsultable
    {
        public int Id { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
    }
}

