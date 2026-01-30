
    using Microsoft.AspNetCore.Mvc;

    namespace WebModl.Controllers
    {
        [ApiController]
        [Route("api/test")]
        public class TestController : ControllerBase
        {
            [HttpGet]
            public IActionResult Get()
            {
                return Ok(new { message = "API работает!", time = DateTime.Now });
            }

            [HttpGet("hello/{name}")]
            public IActionResult SayHello(string name)
            {
                return Ok(new { greeting = $"Привет, {name}!" });
            }
        }
    }

