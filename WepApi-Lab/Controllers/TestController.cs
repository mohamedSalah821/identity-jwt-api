using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WepApi_Lab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("public")]
        [AllowAnonymous]
        public IActionResult Public()
        {
            return Ok("Public Endpoint !");
        }

       [HttpGet("auth")]
        [Authorize]
        public IActionResult Auth()
        {
            return Ok("Authorized User !");
        }

        [HttpGet("student")]
        [Authorize(Roles = "Student")]
        public IActionResult Student()
        {
            return Ok("Student Only !");
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult Admin()
        {
            return Ok("Admin Only !");
        }
    }
}
