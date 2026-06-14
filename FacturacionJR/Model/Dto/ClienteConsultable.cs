namespace FacturacionJR.Model.Dto
{
    public class ClienteConsultable
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string CodigoPostal { get; set; }
        public int RegimenFiscal { get; set; }
        public required string FormaPago { get; set; }
        public int MetodoPago { get; set; }
        public required string RFC { get; set; }
        public required string Email { get; set; }
        public string? Email2 { get; set; }
        public string? Email3 { get; set; }
    }
}

