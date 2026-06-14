using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturaController : ControllerBase
    {
        private readonly FacturaService facturaService;

        public FacturaController(FacturaService facturaService)
        {
            this.facturaService = facturaService;
        }

        [HttpPost]
        public IActionResult Save(FacturaInsertable model)
        {
            var result = facturaService.Save(model);

            return Ok(result);
        }

        [HttpPost("egreso")]
        public IActionResult SaveEgreso(EgresoInsertable model)
        {
            var result = facturaService.SaveEgreso(model);

            return Ok(result);
        }

        [HttpPost("complemento")]
        public IActionResult SaveComplemento(FacturaComplementoInsertable model)
        {
            facturaService.SaveComplemento(model);

            return Ok();
        }

        [HttpGet]
        public IEnumerable<FacturaListable> Get(int year, int month)
        {
            return facturaService.GetAll(year, month);
        }

        [HttpGet("egresos")]
        public IEnumerable<EgresoListable> GetEgresos(int year, int month)
        {
            return facturaService.GetEgresos(year, month);
        }

        [HttpGet("{clienteId}")]
        public IEnumerable<FacturaListable> GetAllByCliente(int clienteId, int year)
        {
            return facturaService.GetAllByCliente(clienteId, year);
        }

        [HttpGet("clientes-nombres")]
        public string[] GetAllClientesNombres()
        {
            return facturaService.GetAllClientesNombres();
        }

        [HttpGet("complemento")]
        public IEnumerable<FacturaComplementoListable> GetComplementosByCliente(int clienteId, int year)
        {
            return facturaService.GetComplementosByCliente(clienteId, year);
        }

        [HttpGet("complemento-year")]
        public IEnumerable<FacturaComplementoListable> GetComplementosByYear(int year)
        {
            return facturaService.GetComplementosByYear(year);
        }

        [HttpGet("min-year")]
        public int GetMinYear()
        {
            return facturaService.GetMinYear();
        }

        [HttpGet("pdf")]
        public byte[]? GetPdf(int facturaId, bool esComplemneto)
        {
            return facturaService.GetPdf(facturaId, esComplemneto);
        }

        [HttpGet("min-year-cliente")]
        public int GetMinYearByCliente(int clienteId)
        {
            return facturaService.GetMinYearByCliente(clienteId);
        }

        [HttpPut("{id}")]
        public IActionResult Cancelar(int id, bool setToZero)
        {
            facturaService.Cancelar(id, setToZero);
            return Ok();
        }

        [HttpPut("set-to-zero/{id}")]
        public IActionResult SetToZero(int id)
        {
            facturaService.SetToZero(id);
            return Ok();
        }

        [HttpPut("cancelar-complemento")]
        public IActionResult CancelarComplemento(int id)
        {
            facturaService.CancelarComplemento(id);
            return Ok();
        }

        [HttpPut("marcar")]
        public IActionResult Marcar(int facturaId, bool pagado, bool? depositado = null)
        {
            facturaService.MarcarPagadoDepositado(facturaId, pagado, depositado);
            return Ok();
        }

        [HttpPut("nota-credito")]
        public IActionResult ModificarNotaCredito(int facturaId, decimal monto)
        {
            facturaService.ModificarNotaCredito(facturaId, monto);
            return Ok();
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadPdf(IFormFile pdfFile, int facturaId)
        {
            if (pdfFile == null || pdfFile.Length == 0)
                return BadRequest("No se ha proporcionado un archivo válido.");

            using (var memoryStream = new MemoryStream())
            {
                await pdfFile.CopyToAsync(memoryStream);

                facturaService.GuardarPdf(memoryStream, facturaId);

                return Ok();
            }
        }

        [HttpPost("upload-complemento")]
        public async Task<IActionResult> UploadComplementoPdf(IFormFile pdfFile, int facturaId)
        {
            if (pdfFile == null || pdfFile.Length == 0)
                return BadRequest("No se ha proporcionado un archivo válido.");

            using (var memoryStream = new MemoryStream())
            {
                await pdfFile.CopyToAsync(memoryStream);

                facturaService.GuardarComplementoPdf(memoryStream, facturaId);

                return Ok(memoryStream.ToArray());
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            facturaService.Delete(id);

            return Ok();
        }
    }
}

