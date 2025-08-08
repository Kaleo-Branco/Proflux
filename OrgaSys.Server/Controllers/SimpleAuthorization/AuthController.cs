using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Service.Connection;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;
using System.Collections.Concurrent;

namespace OrgaSys.Server.Controllers.SimpleAuthorization
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;

        private static ConcurrentDictionary<string, (string Email, DateTime Expiry)> _refreshTokens = new();
        private static readonly int RefreshTokenExpiryDays = 7;

        public AuthController(IUsuarioService usuarioService, IConfiguration configuration)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
        }

        [HttpPost("usuario")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (request.Email == "teste@gmail.com" && request.Password == "1234")
            {
                var jwtGenerator = new GenerateJwtToken();
                var token = jwtGenerator.GenerateJwtTokenMethod(request.Email, "teste@gmail.com", _configuration);

                var refreshToken = Guid.NewGuid().ToString();
                var expiry = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
                _refreshTokens[refreshToken] = (request.Email, expiry);

                return Ok(new { token, refreshToken });
            }

            return Unauthorized(new { message = "Invalid credentials" });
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
            var token = jwtGenerator.GenerateJwtTokenMethod(info.Email, info.Email, _configuration);

            // Gera novo refresh token
            var newRefreshToken = Guid.NewGuid().ToString();
            var expiry = DateTime.UtcNow.AddDays(RefreshTokenExpiryDays);
            _refreshTokens[newRefreshToken] = (info.Email, expiry);
            _refreshTokens.TryRemove(request.RefreshToken, out _);

            return Ok(new { token, refreshToken = newRefreshToken });
        }

        [HttpGet("dados-seguros")]
        [Authorize]
        public IActionResult DadosSeguros()
        {
            return Ok(new { message = "Você acessou uma rota protegida!" });
        }

        private IActionResult Ok(object value)
        {
            return new OkObjectResult(value);
        }

        [HttpGet("teste")]
        public string Test()
        {
            return "API is working";
        }
    }

    // DTO para refresh
    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
    }
}
