using FacturacionJR.Model.Dto;
using FacturacionJR.Services;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteArrendamientoController : ControllerBase
    {
        private readonly ClienteArrendamientoService _service;

        public ClienteArrendamientoController(ClienteArrendamientoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IEnumerable<ClienteArrendamientoListable> Get()
        {
            return _service.GetAll();
        }

        [HttpGet("{id}")]
        public ClienteArrendamientoConsultable Get(int id)
        {
            return _service.Get(id);
        }

        [HttpPost]
        public IActionResult Post(ClienteArrendamientoInsertable model)
        {
            return Ok(_service.Save(model));
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, ClienteArrendamientoConsultable model)
        {
            model.Id = id;
            _service.Update(model);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
    }
}
