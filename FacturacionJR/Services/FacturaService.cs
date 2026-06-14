using System.Linq.Expressions;
using ConceptoProductocionJR.Model.Dto;
using FacturacionJR.Exceptions;
using FacturacionJR.Model;
using FacturacionJR.Model.Dto;
using FacturacionJR.Repository;
using Entity = FacturacionJR.Model.Factura;

namespace FacturacionJR.Services
{
    public class FacturaService
    {
        private readonly EfRepository<Entity, int> _repository;
        private readonly EfRepository<FacturaComplemento, int> _complementoRepository;
        private readonly EfRepository<ConceptoProducto, int> _conceptoProdctoRespository;
        private readonly EfRepository<Cliente, int> _clienteRespository;

        public FacturaService(EfRepository<Entity, int> repository, EfRepository<ConceptoProducto, int> conceptoProdctoRespository, EfRepository<Cliente, int> clienteRespository, EfRepository<FacturaComplemento, int> complementoRepository)
        {
            _repository = repository;
            _conceptoProdctoRespository = conceptoProdctoRespository;
            _clienteRespository = clienteRespository;
            _complementoRepository = complementoRepository;
        }

        public IEnumerable<FacturaListable> GetAll(int year, int month)
            => GetAll(x => x.Fecha.Year == year && x.Fecha.Month == month && !x.EsEgreso);

        public IEnumerable<EgresoListable> GetEgresos(int year, int month)
            => GetEgresos(x => x.Fecha.Year == year && x.Fecha.Month == month && x.EsEgreso);

        public byte[]? GetPdf(int facturaId, bool esComplemento)
        {
            return esComplemento
                    ? _complementoRepository.Get(facturaId).Pdf
                    : _repository.Get(facturaId).Pdf;
        }

        private IEnumerable<FacturaListable> GetAll(Expression<Func<Entity, bool>>? predicate = null)
        {
            var result = _repository.Query(predicate).Select(x => new FacturaListable
            {
                Id = x.Id,
                Cliente = x.Cliente.Nombre,
                Correo = x.Cliente.Email,
                RFC = x.Cliente.RFC,
                FormaPago = x.FormaPago,
                MetodoPago = x.MetodoPago,
                ClienteId = x.ClienteId,
                Folio = x.Folio,
                FolioFiscal = x.FolioFiscal,
                EsFacturaGlobal = x.EsFacturaGlobal,
                Cancelada = x.Cancelada,
                Fecha = x.Fecha,
                Importe = x.Importe,
                EsSustituto = x.EsSustituto,
                Depositado = x.Depositado,
                Pagado = x.Pagado,
                HasPdf = x.Pdf != null,
                ConceptoProductos = x.Conceptos.Select(x => new ConceptoProductoListable
                {
                    Descripcion = x.Descripcion,
                    Cantidad = x.Cantidad,
                    Precio = x.Precio
                })
            });

            return result;
        }

        private IEnumerable<EgresoListable> GetEgresos(Expression<Func<Entity, bool>>? predicate = null)
        {
            var result = _repository.Query(predicate).Select(x => new EgresoListable
            {
                Id = x.Id,
                Proveedor = x.Proveedor,
                RFC = x.RFC,
                FormaPago = x.FormaPago,
                MetodoPago = x.MetodoPago,
                Folio = x.Folio,
                FolioFiscal = x.FolioFiscal,
                Fecha = x.Fecha,
                Importe = x.NotaCredito != null
                    ? x.Importe - x.NotaCredito.Value
                    : x.Importe,
                NotaCredito = x.NotaCredito ?? 0,
                HasPdf = x.Pdf != null,
                ConceptoProductos = x.Conceptos.Select(x => new ConceptoProductoListable
                {
                    Descripcion = x.Descripcion,
                    Cantidad = x.Cantidad,
                    Precio = x.Precio
                })
            });

            return result;
        }

        public void Cancelar(int id, bool setToZero)
        {
            var entity = _repository.Query(x => x.Id == id).FirstOrDefault();

            if (entity != null)
            {
                entity.Cancelada = true;
                entity.EsFacturaGlobal = false;
                entity.EsSustituto = false;
                entity.Pagado = false;
                entity.Depositado = false;

                if (setToZero)
                {
                    entity.Importe = 0;
                }

                _repository.SaveChanges();
            }
        }

        public void SetToZero(int id)
        {
            var entity = _repository.Query(x => x.Id == id).FirstOrDefault();

            if (entity != null)
            {
                entity.Importe = 0;

                _repository.SaveChanges();
            }
        }

        public void CancelarComplemento(int id)
        {
            var entity = _complementoRepository.Query(x => x.Id == id).FirstOrDefault();

            if (entity != null)
            {
                entity.Cancelada = true;
                entity.Facturas = null;

                _complementoRepository.SaveChanges();
            }
        }

        public int GetMinYear()
        {
            if (!_repository.Query().Any())
            {
                return DateTime.Now.Year;
            }

            return _repository.Query().Select(x => x.Fecha.Date.Year).Distinct().Min();
        }

        public int GetMinYearByCliente(int clienteId)
        {
            var result = _repository.Query(x => x.ClienteId == clienteId);

            if (!result.Any())
            {
                return DateTime.Now.Year;
            }

            return result.Select(x => x.Fecha.Date.Year).Distinct().Min();
        }

        public void GuardarPdf(MemoryStream data, int facturaId)
        {
            var factura = _repository.Get(facturaId);

            factura.Pdf = data.ToArray();

            _repository.SaveChanges();
        }

        public void GuardarComplementoPdf(MemoryStream data, int facturaId)
        {
            var factura = _complementoRepository.Get(facturaId);

            factura.Pdf = data.ToArray();

            _complementoRepository.SaveChanges();
        }

        public IEnumerable<FacturaListable> GetAllByCliente(int clienteId, int year)
            => GetAll(x => x.ClienteId == clienteId && x.Fecha.Year == year && !x.EsEgreso);

        public string[] GetAllClientesNombres()
            => _clienteRespository.Query().Select(x => x.Nombre).Distinct().ToArray();

        public IEnumerable<FacturaComplementoListable> GetComplementosByCliente(int clienteId, int year)
            => _complementoRepository.Query(x => x.ClienteId == clienteId && x.Fecha.Year == year)
            .Select(x => new FacturaComplementoListable
            {
                Folio = x.Folio,
                FolioFiscal = x.FolioFiscal,
                Cancelada = x.Cancelada,
                Fecha = x.Fecha,
                Id = x.Id,
                Facturas = x.Facturas,
                Importe = x.Importe,
                HasPdf = x.Pdf != null
            });

        public IEnumerable<FacturaComplementoListable> GetComplementosByYear(int year)
            => _complementoRepository.Query(x => x.Fecha.Year == year)
            .Select(x => new FacturaComplementoListable
            {
                Folio = x.Folio,
                FolioFiscal = x.FolioFiscal,
                Cancelada = x.Cancelada,
                Fecha = x.Fecha,
                Id = x.Id,
                Facturas = x.Facturas,
                Cliente = x.Cliente.Nombre,
                Importe = x.Importe,
                HasPdf = x.Pdf != null
            });

        public FacturaListable Save(FacturaInsertable model)
        {
            var cliente = _clienteRespository.Query(x => x.Nombre == model.Cliente).FirstOrDefault();

            if (cliente != null)
            {
                var entity = new Entity
                {
                    Folio = model.Folio,
                    FolioFiscal = model.FolioFiscal,
                    Importe = model.Importe,
                    Cancelada = false,
                    EsFacturaGlobal = model.EsFacturaGlobal,
                    EsSustituto = model.EsSustituto,
                    Fecha = model.Fecha,
                    FormaPago = model.FormaPago,
                    MetodoPago = model.MetodoPago,
                    ClienteId = cliente.Id,
                    EsEgreso = false
                };

                _repository.Add(entity);
                _repository.SaveChanges();

                if (model.ConceptoProductos != null)
                {
                    _conceptoProdctoRespository.AddMany(model.ConceptoProductos
                        .Select(x => new ConceptoProducto
                        {
                            FacturaId = entity.Id,
                            Descripcion = x.Descripcion,
                            Precio = x.Precio,
                            Cantidad = x.Cantidad
                        }));

                    _repository.SaveChanges();
                }

                return GetAll(x => x.Id == entity.Id).FirstOrDefault();
            }

            else
            {
                throw new Exception("Cliente no existente en los registros del sistema.");
            }
        }

        public EgresoListable SaveEgreso(EgresoInsertable model)
        {
            var entity = new Entity
            {
                Folio = model.Folio,
                FolioFiscal = model.FolioFiscal,
                Importe = model.Importe,
                Cancelada = false,
                Fecha = model.Fecha,
                FormaPago = model.FormaPago,
                MetodoPago = model.MetodoPago,
                EsEgreso = true,
                Proveedor = model.Proveedor,
                RFC = model.RFC
            };

            _repository.Add(entity);
            _repository.SaveChanges();

            if (model.ConceptoProductos != null)
            {
                _conceptoProdctoRespository.AddMany(model.ConceptoProductos
                    .Select(x => new ConceptoProducto
                    {
                        FacturaId = entity.Id,
                        Descripcion = x.Descripcion,
                        Precio = x.Precio,
                        Cantidad = x.Cantidad
                    }));

                _repository.SaveChanges();
            }

            return GetEgresos(x => x.Id == entity.Id).FirstOrDefault();
        }

        public void SaveComplemento(FacturaComplementoInsertable model)
        {
            var cliente = _clienteRespository.Query(x => x.Id == model.ClienteId).FirstOrDefault();

            if (cliente != null)
            {
                var entity = new FacturaComplemento
                {
                    Facturas = model.Facturas,
                    Folio = model.Folio,
                    FolioFiscal = model.FolioFiscal,
                    Importe = model.Importe,
                    Cancelada = false,
                    Fecha = model.Fecha,
                    ClienteId = cliente.Id
                };

                _complementoRepository.Add(entity);
                _complementoRepository.SaveChanges();
            }
        }

        public void MarcarPagadoDepositado(int facturaId, bool pagado, bool? depositado)
        {
            var factura = _repository.Get(facturaId);

            if (factura != null)
            {
                factura.Depositado = depositado;
                factura.Pagado = pagado;

                _repository.Update(factura);
                _repository.SaveChanges();
            }
        }

        public void ModificarNotaCredito(int facturaId, decimal monto)
        {
            var factura = _repository.Get(facturaId);

            if (factura != null)
            {
                factura.NotaCredito = monto;

                _repository.Update(factura);
                _repository.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var entity = _repository.Get(id);

            if (entity == null)
            {
                throw new NotFoundException("Factura no encontrada");
            }

            _repository.Delete(entity);
            _repository.SaveChanges();
        }
    }
}