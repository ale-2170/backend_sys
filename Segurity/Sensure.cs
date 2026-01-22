using backend_sys.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace backend_sys.Segurity
{
    public class Sensure
    {
        private readonly IConfiguration _configuration;

        public Sensure(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string EncriptarClave(string clave)
        {
            // Usando SHA256 para encriptar la clave
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Convertir la clave a un arreglo de bytes y calcular el hash
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(clave));
                // Convertir el arreglo de bytes a una cadena hexadecimal
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
        public string GenerateJwtToken(Usuario usuario)
        {
            var claims = new[]
            {
              new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
              new Claim(ClaimTypes.Name, usuario.Nombre!),
              new Claim(ClaimTypes.Email, usuario.Email!),

            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("TuClaveSecretaSuperLarga1234567890MasDe32Caracteres!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
               issuer: "TuApp",
               audience: "TuAppUsers",
               claims: claims,
               expires: DateTime.UtcNow.AddHours(8),
               signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    } 
}



