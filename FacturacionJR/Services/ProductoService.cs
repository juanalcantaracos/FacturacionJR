using System.Linq.Expressions;
using FacturacionJR.Exceptions;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.Producto;

namespace FacturacionJR.Services
{
    public class ProductoService
    {
        private readonly EfRepository<Entity, int> _repository;

        public ProductoService(EfRepository<Entity, int> repository)
        {
            _repository = repository;
        }

        public IEnumerable<ProductoListable> GetAll(Expression<Func<Entity, bool>> predicate = null)
        {
            var result = _repository.Query(predicate).Select(x => new ProductoListable
            {
                Id = x.Id,
                Descripcion = x.Descripcion,
                Precio = x.Precio
            });

            return result;
        }

        public ProductoConsultable Get(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Producto no encontrado");
            }

            return new ProductoConsultable
            {
                Id = entity.Id,
                Descripcion = entity.Descripcion,
                Precio = entity.Precio
            };
        }

        public int Save(ProductoInsertable model)
        {
            var entity = new Entity
            {
                Descripcion = model.Descripcion,
                Precio = model.Precio
            };

            _repository.Add(entity);
            _repository.SaveChanges();

            return entity.Id;
        }

        public void Update(ProductoConsultable model)
        {
            var entity = _repository.Get(model.Id);

            entity.Descripcion = model.Descripcion;
            entity.Precio = model.Precio;

            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Producto no encontrado");
            }

            _repository.Delete(entity);
            _repository.SaveChanges();
        }
    }
}