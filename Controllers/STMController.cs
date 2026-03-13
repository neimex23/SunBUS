using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SunBus.Controllers
{
    [ApiController]
    [Route("api/stm")]
    public class STMController : ControllerBase
    {
        private readonly STMService _stm;

        public STMController(STMService stm)
        {
            _stm = stm;
        }

        [HttpGet("recorrido/{linea}")]
        public async Task<IActionResult> GetRecorrido(string linea, [FromQuery] string? variante)
        {
            var data = await _stm.GetRecorrido(linea, variante);

            return Content(data, "application/json");
        }

        [HttpGet("nombre/{linea}")]
        public async Task<IActionResult> GetLinea(string linea)
        {
            var data = await _stm.GetLineaInfo(linea);

            return Ok(data);
        }

    }
}
