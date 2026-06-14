namespace FacturacionJR.Model.Dto
{
    public class ClienteArrendamientoConsultable
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? RFC { get; set; }
        public string? Email { get; set; }
        public string? Notas { get; set; }
    }
}
