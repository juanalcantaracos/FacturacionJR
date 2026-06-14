using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoService clienteService;

        public ProductoController(ProductoService clienteService)
        {
            this.clienteService = clienteService;
        }

        [HttpGet("{id}")]
        public ProductoConsultable Get(int id)
        {
            return clienteService.Get(id);
        }

        [HttpGet]
        public IEnumerable<ProductoListable> Get()
        {
            return clienteService.GetAll();
        }

        [HttpPost]
        public IActionResult Save(ProductoInsertable model)
        {
            var result = clienteService.Save(model);

            return Ok(result);
        }

        [HttpPut]
        public IActionResult Update(ProductoConsultable model)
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

