using System.Linq.Expressions;
using FacturacionJR.Exceptions;
using FacturacionJR.Model;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.Lectura;

namespace FacturacionJR.Services
{
    public class LecturaService
    {
        private readonly EfRepository<Entity, int> _repository;

        public LecturaService(EfRepository<Entity, int> repository)
        {
            _repository = repository;
        }

        public IEnumerable<LecturaListable> GetAll(Expression<Func<Entity, bool>> predicate = null)
        {
            var result = _repository.Query(predicate)
                .OrderByDescending(x => x.Fecha)
                .Select(x => new LecturaListable
                {
                    Id = x.Id,
                    ClienteId = x.ClienteId,
                    ClienteNombre = x.ClienteNombre,
                    Anio = x.Anio,
                    Mes = x.Mes,
                    Valor = x.Valor,
                    Fecha = x.Fecha
                });

            return result;
        }

        public IEnumerable<LecturaListable> GetByClienteAndYear(int clienteId, int año)
        {
            return GetAll(x => x.ClienteId == clienteId && x.Anio == año);
        }

        public LecturaConsultable Get(int id)
        {
            var result = _repository.Query(x => x.Id == id).Select(x => new LecturaConsultable
            {
                Id = x.Id,
                ClienteId = x.ClienteId,
                ClienteNombre = x.ClienteNombre,
                Anio = x.Anio,
                Mes = x.Mes,
                Valor = x.Valor,
                Fecha = x.Fecha
            }).FirstOrDefault();

            if (result == null)
            {
                throw new NotFoundException("Lectura no encontrada");
            }

            return result;
        }

        public int Save(LecturaInsertable model)
        {
            // Always create a new record as requested by the user
            var entity = new Entity
            {
                ClienteId = model.ClienteId,
                ClienteNombre = model.ClienteNombre,
                Anio = model.Anio,
                Mes = model.Mes,
                Valor = model.Valor,
                Fecha = model.Fecha != default ? model.Fecha : DateTime.Now
            };
            
            _repository.Add(entity);
            _repository.SaveChanges();

            return entity.Id;
        }

        public void Update(LecturaConsultable model)
        {
            var entity = _repository.Get(model.Id);

            if (entity == null)
            {
                throw new NotFoundException("Lectura no encontrada");
            }

            entity.Valor = model.Valor;
            entity.Fecha = model.Fecha; // Now allowing date correction too

            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Lectura no encontrada");
            }

            _repository.Delete(entity);
            _repository.SaveChanges();
        }
    }
}
