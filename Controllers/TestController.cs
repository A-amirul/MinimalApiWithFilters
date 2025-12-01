using Microsoft.AspNetCore.Mvc;
using MinimalApiWithFilters.Exceptions;

namespace MinimalApiWithFilters.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] bool throwError = false)
        {
            if (throwError)
            {
                throw new MyCustomException("A custom error occurred.");
            }

            return Ok(new { message = "Success" });
        }
    }
}
