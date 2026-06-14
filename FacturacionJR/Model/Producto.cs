using System.ComponentModel.DataAnnotations;

namespace FacturacionJR.Model
{
    public class Producto
	{
		public int Id { get; set; }

        [StringLength(200)]
		[Required]
        public required string Descripcion { get; set; }

		public decimal Precio { get; set; }
	}
}
