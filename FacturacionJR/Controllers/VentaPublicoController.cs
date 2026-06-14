using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentaPublicoController : ControllerBase
    {
        private readonly VentaPublicoService _ventaPublicoService;

        public VentaPublicoController(VentaPublicoService ventaPublicoService)
        {
            _ventaPublicoService = ventaPublicoService;
        }

        [HttpGet]
        public IEnumerable<VentaPublicoListable> GetAll(int year, int month)
        {
            return _ventaPublicoService.GetAll(year, month);
        }

        [HttpPost]
        public IActionResult Save(VentaPublicoInsertable model)
        {
            var result = _ventaPublicoService.Save(model);

            return Ok(result);
        }

        [HttpPut]
        public IActionResult Update(VentaPublicoConsultable model)
        {
            _ventaPublicoService.Update(model);

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _ventaPublicoService.Delete(id);

            return Ok();
        }
    }
}