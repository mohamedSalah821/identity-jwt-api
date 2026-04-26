using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WepApi_Lab.DTOs.Role;
using WepApi_Lab.Models.Auth;

namespace WepApi_Lab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {

        /*------------------------------------------------------------------*/
        private readonly RoleManager<ApplicationRole> _roleManager;
        /*------------------------------------------------------------------*/
        public RolesController(RoleManager<ApplicationRole> roleManager)
        {
            _roleManager = roleManager;
        }
        /*------------------------------------------------------------------*/
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] RoleCreateDto roleCreateDto)
        {
            ApplicationRole applicationRole = new ApplicationRole
            {
                Name = roleCreateDto.Name,
            };
            var result = await _roleManager.CreateAsync(applicationRole);
            return Ok(result);
        }

    }
}
