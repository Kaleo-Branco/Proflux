using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;
using System.Collections.Concurrent;

namespace OrgaSys.Server.Controllers.SimpleAuthorization
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProjetoService _projetoService;
        private readonly IConfiguration _configuration;

        private static ConcurrentDictionary<string, (int UsuarioId, string NomeUsuario, string Email, int EmpresaId, string TenantName, DateTime Expiry)> _refreshTokens = new();
        private static readonly int RefreshTokenExpiryDays = 7;

        public AuthController(IUsuarioService usuarioService, IConfiguration configuration, IProjetoService projetoService, ICurrentContextProvider contextProvider) : base(contextProvider)
        {
            _usuarioService = usuarioService;
            _projetoService = projetoService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var loginModel = _usuarioService.Login(request.Email, request.Password);

            if (!SessionFactoryContainer.Current.IsContain("tenant"))
            {
                try
                {
                    var sessionFactoryTenant = SessionFactoryCreator.BuildSessionFactory("tenant", loginModel.ConnectionString);
                    SessionFactoryContainer.Current.Add("tenant", sessionFactoryTenant);
                }
                catch (Exception ex)
                {
                    return BadRequest($"Erro ao criar SessionFactory do tenant: {ex.Message}");
                }
            }

            var jwtGenerator = new GenerateJwtToken();
            var token = jwtGenerator.GenerateJwtTokenMethod(loginModel.Usuario.Id, loginModel.Usuario.Nome, loginModel.Usuario.Email, loginModel.Empresa.Id, loginModel.TenantName, _configuration);

            var refreshToken = Guid.NewGuid().ToString();
            var expiry = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);

            _refreshTokens[refreshToken] = (
                loginModel.Usuario.Id,
                loginModel.Usuario.Nome,
                loginModel.Usuario.Email,
                loginModel.Empresa.Id,
                loginModel.TenantName,
                expiry
            );

            return Ok(new { token, refreshToken });
        }

        [HttpPost("refresh")]
        public IActionResult Refresh([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken) || !_refreshTokens.TryGetValue(request.RefreshToken, out var info))
                return Unauthorized(new { message = "Refresh token inválido" });

            if (info.Expiry < DateTime.UtcNow)
            {
                _refreshTokens.TryRemove(request.RefreshToken, out _);
                return Unauthorized(new { message = "Refresh token expirado" });
            }

            // Gera novo JWT
            var jwtGenerator = new GenerateJwtToken();
            var token = jwtGenerator.GenerateJwtTokenMethod(info.UsuarioId, info.NomeUsuario, info.Email, info.EmpresaId, info.TenantName, _configuration);

            // Gera novo refresh token
            var newRefreshToken = Guid.NewGuid().ToString();
            var expiry = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);

            _refreshTokens[newRefreshToken] = (
                info.UsuarioId,
                info.NomeUsuario,
                info.Email,
                info.EmpresaId,
                info.TenantName,
                expiry
            );

            _refreshTokens.TryRemove(request.RefreshToken, out _);

            return Ok(new { token, refreshToken = newRefreshToken });
        }

        [HttpGet("dados-seguros")]
        [Authorize]
        public IActionResult DadosSeguros()
        {
            return Ok(new { message = "Você acessou uma rota protegida!" });
        }
    }

    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
    }
}
