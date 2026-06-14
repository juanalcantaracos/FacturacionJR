using FacturacionJR.Exceptions;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.ProductoFactura;

namespace FacturacionJR.Services
{
    public class VentaPublicoService
    {
        private readonly EfRepository<Entity, int> _repository;

        public VentaPublicoService(EfRepository<Entity, int> repository)
        {
            _repository = repository;
        }

        public IEnumerable<VentaPublicoListable> GetAll(int year, int month)
        {
            var result = _repository.Query(x => x.Fecha.Year == year && x.Fecha.Month == month).Select(x => new VentaPublicoListable
            {
                Id = x.Id,
                Producto = x.Producto.Descripcion,
                Precio = x.Precio,
                Fecha = x.Fecha,
                Cantidad = x.Cantidad,
                ProductoId = x.ProductoId
            });

            return result;
        }

        public int Save(VentaPublicoInsertable model)
        {
            var entity = new Entity
            {
                Cantidad = model.Cantidad,
                ProductoId = model.ProductoId,
                Fecha = DateTime.Now,
                Precio = model.Precio
            };

            _repository.Add(entity);
            _repository.SaveChanges();

            return entity.Id;
        }

        public void Update(VentaPublicoConsultable model)
        {
            var entity = _repository.Get(model.Id);

            entity.Cantidad = model.Cantidad;
            entity.Precio = model.Precio;
            entity.ProductoId = model.ProductoId;

            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Venta no encontrada");
            }

            _repository.Delete(entity);
            _repository.SaveChanges();
        }
    }
}