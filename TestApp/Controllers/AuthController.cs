using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TestApp.Models.DTO;
using TestApp.Repositories;

namespace TestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ItokenRepository itokenRepository;

        public AuthController(UserManager<IdentityUser> userManager ,ItokenRepository itokenRepository)
        {
            this.userManager = userManager;
            this.itokenRepository = itokenRepository;
        }

        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var user = new IdentityUser
            {
                UserName = registerRequestDto.Email,
                Email = registerRequestDto.Email
            };
            var identityResult=await userManager.CreateAsync(user, registerRequestDto.Password);
            if (identityResult.Succeeded)
            {
                if (registerRequestDto.Roles!=null &&registerRequestDto.Roles.Any())
                {
                     identityResult =await userManager.AddToRolesAsync(user, registerRequestDto.Roles);
                    if (identityResult.Succeeded)
                    {
                        return Ok("User registered successfully.");
                    }
                }
            }
            return BadRequest(identityResult.Errors);
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.Username);
            if (user != null)
            {
                var checkUserPassword = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);
                if (checkUserPassword)
                {  
                        var roles = await userManager.GetRolesAsync(user);
                        if (roles != null)
                        {
                            var jwtToken = itokenRepository.CreateJwtToken(user, roles.ToList());
                        var response = new LoginResponseDTO
                        {
                            JWT=jwtToken
                        };
                            return Ok(response );
                        }  
                }
            }
            return BadRequest("Something went wrong ");
        }
    }
}
