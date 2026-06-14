using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService clienteService;

        public ClienteController(ClienteService clienteService)
        {
            this.clienteService = clienteService;
        }

        [HttpGet("{id}")]
        public ClienteConsultable Get(int id)
        {
            return clienteService.Get(id);
        }

        [HttpGet]
        public IEnumerable<ClienteListable> Get()
        {
            return clienteService.GetAll();
        }

        [HttpGet("existe")]
        public bool Existe(string nombre)
        {
            return clienteService.Existe(nombre);
        }

        [HttpPost]
        public IActionResult Save(ClienteInsertable model)
        {
            var result = clienteService.Save(model);

            return Ok(result);
        }

        [HttpPut]
        public IActionResult Update(ClienteConsultable model)
        {
            clienteService.Update(model);

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            clienteService.Delete(id);

            return Ok();
        }
    }
}

