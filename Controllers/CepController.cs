using consumindo_api_cep.Services.CepServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace consumindo_api_cep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CepController : ControllerBase
    {
        private readonly ICepInterface _cepInterface;

        public CepController(ICepInterface cepInterface)
        {
            _cepInterface = cepInterface;
        }

        [HttpGet("{cep}")]
        public async Task<IActionResult> BuscarInformacoesPeloCep(string cep)
        {
            var informacoesCep = await _cepInterface.BuscarCep(cep);
            if (informacoesCep == null)
                return NotFound("Não foi encontrada informações para esse CEP!");

            return Ok(informacoesCep);
        }
    }
}
