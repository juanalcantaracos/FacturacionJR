namespace FacturacionJR.Model.Dto
{
    public class ClienteListable
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string RFC { get; set; }
        public required string FormaPago { get; set; }
        public int MetodoPago { get; set; }
    }
}

