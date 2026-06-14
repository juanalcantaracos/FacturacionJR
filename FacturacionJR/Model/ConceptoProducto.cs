using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class ConceptoProducto
	{
		public int Id { get; set; }

        [StringLength(200)]
		[Required]
        public required string Descripcion { get; set; }

		public decimal Precio { get; set; }

		public decimal Cantidad { get; set; }

		public int FacturaId { get; set; }
	}
}