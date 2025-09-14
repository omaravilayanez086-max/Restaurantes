using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiDeploy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] ML.Usuario usuario)
        {
            if (usuario.UserName == "admin" && usuario.Password == "1234")
            {
                var token = GenerateToken(usuario.UserName, "Administrador");
                return Ok(new { token });
            }
            else if (usuario.UserName == "usuario" && usuario.Password == "1234")
            {
                var token = GenerateToken(usuario.UserName, "Usuario");
                return Ok(new { token });
            }

            return Unauthorized("Credenciales inválidas");
        }

        private string GenerateToken(string userName, string rol)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("clave_super_secreta_para_jwt123456"));

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, rol)
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(2), 
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
