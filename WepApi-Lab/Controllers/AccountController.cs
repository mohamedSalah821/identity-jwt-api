using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using WepApi_Lab.DTOs.Auth;
using WepApi_Lab.Models.Auth;
using WepApi_Lab.Settings;

namespace WepApi_Lab.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        /*-------------------------------------------------------------------------*/
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtSettings _jwtSettings;

        public AccountController
            (UserManager<ApplicationUser> userManager ,
            SignInManager<ApplicationUser> signInManager,
            IOptions<JwtSettings> jwtSettings
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtSettings.Value;
        }
        /*-------------------------------------------------------------------------*/

        [HttpPost]
        [Route("Register")]
        public async Task<ActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var applicationUser = new ApplicationUser()
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.Email.Split('@')[0],
                Email = registerDto.Email,
            };

            IdentityResult Result = await _userManager.CreateAsync(applicationUser, registerDto.Password);
            if (!Result.Succeeded)
            {
                return BadRequest();
            }

            //IdentityResult addRole = await _userManager.AddToRoleAsync(applicationUser, "Admin");
            IdentityResult addRole = await _userManager.AddToRoleAsync(applicationUser, "Student");
            if (!addRole.Succeeded)
            {
                return BadRequest();
            }
            return Ok("Successfully registered user");

        }

        [HttpPost]
        [Route("Login")]
        public async Task<ActionResult> Login(UserLoginDto userLoginDto)
        {
            var user = await _userManager.FindByEmailAsync(userLoginDto.Email);
            if (user is null)
            {
                return Unauthorized("Invalid Email or Password");
            }

            var result = await _userManager.CheckPasswordAsync(user, userLoginDto.Password);
            if (!result)
            {
                return Unauthorized("Invalid Email or Password");
            }

            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id)
                };

            if (!string.IsNullOrEmpty(user.UserName))
                claims.Add(new Claim(ClaimTypes.Name, user.UserName));

            if (!string.IsNullOrEmpty(user.Email))
                claims.Add(new Claim(ClaimTypes.Email, user.Email));
            var roles = await _userManager.GetRolesAsync(user);
            foreach(var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            Console.WriteLine("UserName: " + user.UserName);
            Console.WriteLine("Email: " + user.Email);

            var tokenDto = GenerateToken(claims);
            return Ok(tokenDto);


        }
        /*------------------------------------------------------------------------------*/
        private TokenDto GenerateToken(List<Claim> claims)
        {
            var keyFromConfig = _jwtSettings.SecretKey;
            var keyInBytes = Encoding.UTF8.GetBytes(keyFromConfig);
            var key = new SymmetricSecurityKey(keyInBytes);
            var signingCredentials = new SigningCredentials(key ,SecurityAlgorithms.HmacSha256);
            var expiryDateTime = DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes);

            var jwt = new JwtSecurityToken(
                issuer:_jwtSettings.Issuer,
                audience:_jwtSettings.Audience,
                claims: claims,
                signingCredentials: signingCredentials,
                expires:expiryDateTime
                );

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            var tokenDto = new TokenDto(token, _jwtSettings.DurationInMinutes);
            return tokenDto;
            
        }


    }
}
