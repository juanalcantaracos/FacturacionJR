namespace FacturacionJR.Model.Dto
{
    public class ClienteArrendamientoInsertable
    {
        public string Nombre { get; set; } = string.Empty;
        public string? RFC { get; set; }
        public string? Email { get; set; }
        public string? Notas { get; set; }
    }
}
