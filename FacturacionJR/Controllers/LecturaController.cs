using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LecturaController : ControllerBase
    {
        private readonly LecturaService lecturaService;

        public LecturaController(LecturaService lecturaService)
        {
            this.lecturaService = lecturaService;
        }

        [HttpGet("{id}")]
        public LecturaConsultable Get(int id)
        {
            return lecturaService.Get(id);
        }

        [HttpGet]
        public IEnumerable<LecturaListable> Get(int? clienteId = null, int? año = null)
        {
            if (clienteId.HasValue && año.HasValue)
            {
                return lecturaService.GetByClienteAndYear(clienteId.Value, año.Value);
            }
            return lecturaService.GetAll();
        }

        [HttpPost]
        public IActionResult Save(LecturaInsertable model)
        {
            var result = lecturaService.Save(model);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, LecturaConsultable model)
        {
            model.Id = id;
            lecturaService.Update(model);

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            lecturaService.Delete(id);

            return Ok();
        }
    }
}
