using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrgaSys.Server.Core.Infra
{
    /// <summary>
    /// Responsável por gerar tokens JWT para autenticação e autorização de usuários na aplicação.
    /// Os tokens incluem claims essenciais para identificar o usuário, empresa, tenant e roles.
    /// </summary>
    public class GenerateJwtToken
    {
        /// <summary>
        /// Gera um token JWT sem roles (mantido para compatibilidade).
        /// Chama a sobrecarga principal passando um array vazio de roles.
        /// </summary>
        public string GenerateJwtTokenMethod(int usuarioId, string nomeUsuario, string emailUsuario, int empresaId, string tenantName, IConfiguration configuration)
            => GenerateJwtTokenMethod(usuarioId, nomeUsuario, emailUsuario, empresaId, tenantName, Array.Empty<string>(), configuration);

        /// <summary>
        /// Gera um token JWT contendo informações do usuário, empresa, tenant e roles.
        /// Utiliza configurações do appsettings (chave, issuer, audience, expiração).
        /// </summary>
        /// <param name="usuarioId">ID do usuário autenticado.</param>
        /// <param name="nomeUsuario">Nome do usuário.</param>
        /// <param name="emailUsuario">E-mail do usuário.</param>
        /// <param name="empresaId">ID da empresa associada ao usuário.</param>
        /// <param name="tenantName">Nome do tenant (multi-tenant).</param>
        /// <param name="roles">Lista de roles/perfis do usuário.</param>
        /// <param name="configuration">Configurações da aplicação (IConfiguration).</param>
        /// <returns>Token JWT assinado como string.</returns>
        public string GenerateJwtTokenMethod(int usuarioId, string nomeUsuario, string emailUsuario, int empresaId, string tenantName, IEnumerable<string> roles, IConfiguration configuration)
        {
            // Monta a lista de claims (informações que vão dentro do token)
            var claims = new List<Claim>
            {
                // Claims padrão do JWT
                new Claim(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, emailUsuario ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                // Claims usados pelo CurrentContextProvider
                new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new Claim(ClaimTypes.Email, emailUsuario ?? string.Empty),
                new Claim(ClaimTypes.Name, nomeUsuario ?? string.Empty),

                // Claims customizados para empresa e tenant
                new Claim("EmpresaId", empresaId.ToString()),
                new Claim("TenantName", tenantName ?? string.Empty)
            };

            // Adiciona roles (perfis) se existirem
            if (roles != null)
            {
                foreach (var role in roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
                    claims.Add(new Claim(ClaimTypes.Role, role.Trim()));
            }

            // Cria a chave de assinatura a partir da configuração
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Cria o token JWT com issuer, audience, claims, expiração e assinatura
            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(configuration["Jwt:ExpiresInMinutes"])),
                signingCredentials: creds
            );

            // Serializa o token para string e retorna
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
