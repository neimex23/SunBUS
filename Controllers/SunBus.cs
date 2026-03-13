using Microsoft.AspNetCore.Mvc;

namespace SunBus.Controllers
{
    [ApiController]
    [Route("api/sunbus")]
    public class SunBus : ControllerBase
    {
        private readonly STMService _stm;

        public SunBus(STMService stm)
        {
            _stm = stm;
        }

    }
}
