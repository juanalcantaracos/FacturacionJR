using System.Linq.Expressions;
using FacturacionJR.Exceptions;
using FacturacionJR.Model;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.Cliente;

namespace FacturacionJR.Services
{
    public class ClienteService
    {
        private readonly EfRepository<Entity, int> _repository;
        private readonly EfRepository<Factura, int> _facturaRFepository;

        public ClienteService(EfRepository<Entity, int> repository, EfRepository<Factura, int> facturaRFepository)
        {
            _repository = repository;
            _facturaRFepository = facturaRFepository;
        }

        public IEnumerable<ClienteListable> GetAll(Expression<Func<Entity, bool>> predicate = null)
        {
            var result = _repository.Query(predicate).Select(x => new ClienteListable
            {
                Id = x.Id,
                Nombre = x.Nombre,
                RFC = x.RFC,
                FormaPago = x.FormaPago,
                MetodoPago = x.MetodoPago
            });

            return result;
        }

        public bool Existe(string nombre)
        {
            return _repository.Query(x => x.Nombre == nombre).Any();
        }

        public ClienteConsultable Get(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Cliente no encontrado");
            }

            return new ClienteConsultable
            {
                Id = entity.Id,
                Nombre = entity.Nombre,
                CodigoPostal = entity.CodigoPostal,
                Email = entity.Email,
                Email2 = entity.Email2,
                Email3 = entity.Email3,
                RFC = entity.RFC,
                FormaPago = entity.FormaPago,
                MetodoPago = entity.MetodoPago,
                RegimenFiscal = entity.RegimenFiscal
            };
        }

        public int Save(ClienteInsertable model)
        {
            var entity = new Entity
            {
                Nombre = model.Nombre,
                CodigoPostal = model.CodigoPostal,
                Email = model.Email,
                Email2 = model.Email2,
                Email3 = model.Email3,
                RFC = model.RFC,
                FormaPago = model.FormaPago,
                MetodoPago = model.MetodoPago,
                RegimenFiscal = model.RegimenFiscal
            };

            _repository.Add(entity);
            _repository.SaveChanges();

            return entity.Id;
        }

        public void Update(ClienteConsultable model)
        {
            var entity = _repository.Get(model.Id);

            entity.Nombre = model.Nombre;
            entity.CodigoPostal = model.CodigoPostal;
            entity.Email = model.Email;
            entity.Email2 = model.Email2;
            entity.Email3 = model.Email3;
            entity.RFC = model.RFC;
            entity.FormaPago = model.FormaPago;
            entity.MetodoPago = model.MetodoPago;
            entity.RegimenFiscal = model.RegimenFiscal;

            _repository.Update(entity);
            _repository.SaveChanges();
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Cliente no encontrado");
            }

            var tieneFacturas = _facturaRFepository.Query(x => x.ClienteId == id).Any();

            if (tieneFacturas)
            {
                throw new BadRequestException("No es posible eliminar este cliente debido a que tiene facturas registradas.");
            }

            _repository.Delete(entity);
            _repository.SaveChanges();
        }
    }
}