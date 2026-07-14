using Microsoft.AspNetCore.Mvc;

namespace HelloDockerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApiController : ControllerBase
    {
        [HttpGet("hello")]
        public IActionResult Hello()
        {
            return Ok(new
            {
                Message = "Hello from Docker!",
                Status = "API is running successfully 🚀"
            });
        }

        [HttpGet("student")]
        public IActionResult Student()
        {
            return Ok(new
            {
                Name = "Mansimran",
                Course = "B.Tech CSE",
                Project = "Learning Docker"
            });
        }
    }
}