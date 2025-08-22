using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrgaSys.Server.Core.Infra
{
    public class GenerateJwtToken
    {
        // Mantém o método existente chamando o novo sem roles
        public string GenerateJwtTokenMethod(int usuarioId, string nomeUsuario, string emailUsuario, int empresaId, string tenantName, IConfiguration configuration)
            => GenerateJwtTokenMethod(usuarioId, nomeUsuario, emailUsuario, empresaId, tenantName, Array.Empty<string>(), configuration);

        public string GenerateJwtTokenMethod(int usuarioId, string nomeUsuario, string emailUsuario, int empresaId, string tenantName, IEnumerable<string> roles, IConfiguration configuration)
        {
            var claims = new List<Claim>
            {
                // mantém os JWT Registerado
                new Claim(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, emailUsuario ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                // adiciona os ClaimTypes usados pelo CurrentContextProvider
                new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new Claim(ClaimTypes.Email, emailUsuario ?? string.Empty),
                new Claim(ClaimTypes.Name, nomeUsuario ?? string.Empty),

                // custom
                new Claim("EmpresaId", empresaId.ToString()),
                new Claim("TenantName", tenantName ?? string.Empty)
            };

            if (roles != null)
            {
                foreach (var role in roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
                    claims.Add(new Claim(ClaimTypes.Role, role.Trim()));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(configuration["Jwt:ExpiresInMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
