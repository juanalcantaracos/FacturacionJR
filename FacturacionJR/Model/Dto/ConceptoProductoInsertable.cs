namespace ConceptoProductocionJR.Model.Dto
{
    public class ConceptoProductoListable

	{
		public ConceptoProductoListable()
		{
		}

		public required string Descripcion { get; set; }
		public decimal Cantidad { get; set; }
		public decimal Precio { get; set; }
	}
}

