using FacturacionJR.Services;
using FacturacionJR.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace FacturacionJR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsoInternoController : ControllerBase
    {
        private readonly UsoInternoService _usoInternoService;

        public UsoInternoController(UsoInternoService usoInternoService)
        {
            _usoInternoService = usoInternoService;
        }

        [HttpGet]
        public IEnumerable<UsoInternoListable> GetAll(int year, int month)
        {
            return _usoInternoService.GetAll(year, month);
        }

        [HttpPost]
        public IActionResult Save(UsoInternoInsertable model)
        {
            var result = _usoInternoService.Save(model);

            return Ok(result);
        }

        [HttpPut]
        public IActionResult Update(UsoInternoConsultable model)
        {
            _usoInternoService.Update(model);

            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _usoInternoService.Delete(id);

            return Ok();
        }
    }
}

