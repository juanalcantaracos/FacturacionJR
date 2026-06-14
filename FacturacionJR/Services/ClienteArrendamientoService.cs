using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.ClienteArrendamiento;

namespace FacturacionJR.Services
{
    public class ClienteArrendamientoService
    {
        private readonly EfRepository<Entity, int> _repository;

        public ClienteArrendamientoService(EfRepository<Entity, int> repository)
        {
            _repository = repository;
        }

        public IEnumerable<ClienteArrendamientoListable> GetAll()
        {
            return _repository.Query().Select(x => new ClienteArrendamientoListable
            {
                Id = x.Id,
                Nombre = x.Nombre,
                RFC = x.RFC,
                Email = x.Email
            }).ToList();
        }

        public ClienteArrendamientoConsultable Get(int id)
        {
            var entity = _repository.Get(id);
            if (entity == null) throw new KeyNotFoundException();

            return new ClienteArrendamientoConsultable
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                RFC = entity.RFC,
                Email = entity.Email,
                Notas = entity.Notas
            };
        }

        public int Save(ClienteArrendamientoInsertable model)
        {
            var entity = new Entity
            {
                Nombre = model.Nombre,
                RFC = model.RFC,
                Email = model.Email,
                Notas = model.Notas
            };

            _repository.Add(entity);
            _repository.SaveChanges();

            return entity.Id;
        }

        public void Update(ClienteArrendamientoConsultable model)
        {
            var entity = _repository.Get(model.Id);
            if (entity == null) throw new KeyNotFoundException();

            entity.Nombre = model.Nombre;
            entity.RFC = model.RFC;
            entity.Email = model.Email;
            entity.Notas = model.Notas;

            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);
            if (entity != null)
            {
                _repository.Delete(entity);
                _repository.SaveChanges();
            }
        }
    }
}
