using CoreSystem.BL.Services;
using CoreSystem.Identity.Models;
using CoreSystem.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CoreSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Users> _userManager;
        private readonly SignInManager<Users> _signInManager;
        private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthController(UserManager<Users> userManager, SignInManager<Users> signInManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = configuration;
            _roleManager = roleManager;
        }

        [HttpPost("register")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var user = new Users
            {
                Id = Guid.NewGuid().ToString(),
                FullName = model.Username,
                Email = model.Email,
                UserName = model.Username,
                NormalizedUserName = model.Username.ToUpper(),
                NormalizedEmail = model.Email.ToUpper(),
                CreatedAt = DateTime.UtcNow,
                PhoneNumberConfirmed = false,
                TwoFactorEnabled = false,
                LockoutEnabled = false,
                AccessFailedCount = 0
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // Step 2: Ensure the role exists
            //var roleExists = await _roleManager.RoleExistsAsync(model.RoleName);
            //if (!roleExists)
            //{
            //    var roleResult = await _roleManager.CreateAsync(new IdentityRole(model.RoleName));
            //    if (!roleResult.Succeeded)
            //        return StatusCode(500, "Failed to create role.");
            //}

            var roleAssignResult = await _userManager.AddToRoleAsync(user, model.RoleName);
            if (!roleAssignResult.Succeeded)
                return StatusCode(500, "Failed to assign role to user.");

            return Ok("User registered and role assigned");
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByNameAsync(model.Username);
            if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
            {
                var roles = await _userManager.GetRolesAsync(user);
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes("super_secret_key_12345");
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Issuer = _config["Jwt:Issuer"],
                    Audience = _config["Jwt:Audience"],  // This must match
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, user.UserName)
                    }),
                                    Expires = DateTime.UtcNow.AddHours(1),
                                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"])),
                        SecurityAlgorithms.HmacSha256Signature
                    )
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                licenseServices.LoadConfiguration(_config);
                var validLicense = licenseServices.pruefeProductKey(
                    _config["WawiHost:LicenseKey"],
                    _config["WawiHost:Email"]
                );
                if (!validLicense)
                {
                    return BadRequest("license End.");
                }
                return Ok(new { token = tokenHandler.WriteToken(token) , role = roles.FirstOrDefault()} );
            }
            return Unauthorized();
        }

        [HttpPost("CreateRole")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateRolesAsync(string roleName)
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded)
                return StatusCode(500, "Failed to create role.");
            return Ok("The role created Successfully");
        }

        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            var rolesDto = roles.Select(r => new
            {
                roleId = r.Id,
                name = r.Name
            }).ToList();

            return Ok(rolesDto);
        }

        [HttpGet("Liences")]
        public async Task<IActionResult> CheckLiences()
        {
            licenseServices.LoadConfiguration(_config);
            var validLicense = licenseServices.pruefeProductKey(
                _config["WawiHost:LicenseKey"],
                _config["WawiHost:Email"]
            );
            if (!validLicense)
            {
                return BadRequest( false);
            }

            return Ok(true);
        }



    }
}
