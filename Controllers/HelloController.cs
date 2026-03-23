using Microsoft.AspNetCore.Mvc;

namespace MyDotNetApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Hello Ayan! .NET CI/CD is working 🚀";
        }
    }
}
