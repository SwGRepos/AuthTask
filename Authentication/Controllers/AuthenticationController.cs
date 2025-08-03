using Authentication.Data;
using Authentication.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Authentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly DbContextClass _context;
        public AuthenticationController(DbContextClass context)
        {
            _context = context;
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] Login user)
        {
            if (user is null)
            {
                return BadRequest("Invalid user request!!!");
            }
            if (!string.IsNullOrEmpty(user.UserName) && !string.IsNullOrEmpty(user.Password))
            {
                var userDetails = _context.UserDetails.FirstOrDefault(x => x.EmailId == user.UserName 
                                              && x.Password == user.Password);
                var userRoles = _context.Roles.FirstOrDefault(x => x.Id == userDetails.RoleId);

                var claims = new List<Claim>();
                claims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()));
                var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Authentication.Utility.ConfigurationManager.AppSetting["JWT:Secret"]));
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
                var tokeOptions = new JwtSecurityToken(
                    issuer: Authentication.Utility.ConfigurationManager.AppSetting["JWT:ValidIssuer"],
                    audience: Authentication.Utility.ConfigurationManager.AppSetting["JWT:ValidAudience"],
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(6),
                    signingCredentials: signinCredentials
                );
                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
                return Ok(new JWTTokenResponse { Id = userDetails.Id, Token = tokenString, EmailId= userDetails.EmailId, Role = userRoles .RoleName});
            }
            return Unauthorized();
        }
    }
}
