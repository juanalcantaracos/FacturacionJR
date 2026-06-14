namespace FacturacionJR.Model.Dto
{
    public class LecturaInsertable
    {
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Mes { get; set; }
        public decimal Valor { get; set; }
        public DateTime Fecha { get; set; }
    }
}
