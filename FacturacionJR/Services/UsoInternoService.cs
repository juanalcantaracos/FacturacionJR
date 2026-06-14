using FacturacionJR.Exceptions;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.UsoInterno;

namespace FacturacionJR.Services
{
    public class UsoInternoService
    {
        private readonly EfRepository<Entity, int> _repository;

        public UsoInternoService(EfRepository<Entity, int> repository)
        {
            _repository = repository;
        }

        public IEnumerable<UsoInternoListable> GetAll(int year, int month)
        {
            var result = _repository.Query(x => x.Fecha.Year == year && x.Fecha.Month == month).Select(x => new UsoInternoListable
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

        public int Save(UsoInternoInsertable model)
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

        public void Update(UsoInternoConsultable model)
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