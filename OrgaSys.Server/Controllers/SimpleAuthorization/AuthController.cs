using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Model.Auth;
using OrgaSys.Server.Service.Services.Sistema;
using OrgaSys.Server.Service.Sistema;
using System.Collections.Concurrent;

namespace OrgaSys.Server.Controllers.SimpleAuthorization
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : BaseApiController
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;
        private readonly IPermissaoService _permissaoService;

        private static ConcurrentDictionary<string, (int UsuarioId, string NomeUsuario, string Email, int EmpresaId, string TenantName, DateTime Expiry)> _refreshTokens = new();
        private static readonly int RefreshTokenExpiryDays = 7;

        public AuthController(IUsuarioService usuarioService, IConfiguration configuration, ICurrentContextProvider contextProvider, IAuthService authService, IPermissaoService permissaoService) : base(contextProvider)
        {
            _usuarioService = usuarioService;
            _configuration = configuration;
            _authService = authService;
            _permissaoService = permissaoService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request) 
        {
            var loginModel = _usuarioService.Login(request.Email, request.Password);

            if (loginModel.Usuario.IsSolicitarNovaSenha)
                return Ok(new { loginModel.Usuario.IsSolicitarNovaSenha });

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

            var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "USER" };
            if (loginModel.Usuario.IsAdmin) roles.Add("ADMIN");

            var permissoesUsuario = _permissaoService.BuscaPermissaoDistinctPorUsuario(loginModel.Usuario, loginModel.Empresa.Id);

            var permissoes = permissoesUsuario
                .Where(p => !string.IsNullOrWhiteSpace(p.Codigo))
                .Select(p => p.Codigo)
                .Distinct()
                .ToList();

            foreach (var permissao in permissoesUsuario)
                if (!string.IsNullOrWhiteSpace(permissao.Codigo))
                    roles.Add(permissao.Codigo);

            var token = jwtGenerator.GenerateJwtTokenMethod(
                loginModel.Usuario.Id,
                loginModel.Usuario.Nome,
                loginModel.Usuario.Email,
                loginModel.Empresa.Id,
                loginModel.TenantName,
                roles,
                _configuration
            );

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

            if (_usuarioService.IsUsuarioGerenteGrupo(loginModel.Usuario.Id, loginModel.Empresa.Id))
                permissoes.Add(PermissionKey.Gerentencia.Principal);

            var usuario = new
            {
                id = loginModel.Usuario.Id,
                nome = loginModel.Usuario.Nome,
                email = loginModel.Usuario.Email,
                empresaId = loginModel.Empresa.Id,
                apelido = loginModel.Usuario.Apelido,
                isAdmin = loginModel.Usuario.IsAdmin,
                grupo = loginModel.Usuario.Grupos?
                                    .Where(g => g != null)
                                    .Select(g => new {
                                        id = g.Id,
                                        nome = g.Nome,
                                        isAdministrador = g.IsGrupoAdministrador
                                    })
                                    .ToList()
            };

            return Ok(new { token, refreshToken, permissoes, usuario });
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

            // Recalcula roles no refresh
            var usuario = _usuarioService.GetById(info.UsuarioId);

            var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "User" };
            if (usuario.IsAdmin) roles.Add("Admin");

            var permissoesUsuario = _permissaoService.BuscaPermissaoDistinctPorUsuario(usuario, usuario.Empresa.Id);
            foreach (var permissao in permissoesUsuario)
                if (!string.IsNullOrWhiteSpace(permissao.Codigo))
                    roles.Add(permissao.Codigo);

            var jwtGenerator = new GenerateJwtToken();
            var token = jwtGenerator.GenerateJwtTokenMethod(
                info.UsuarioId,
                info.NomeUsuario,
                info.Email,
                info.EmpresaId,
                info.TenantName,
                roles,
                _configuration
            );

            return Ok(new { token, refreshToken = request.RefreshToken });
        }

        [HttpPost("novo-acesso")]
        public IActionResult PostNovoAcessoSistema([FromBody] NovoCadastroRequestModel novoCadastroRequestModel)
        {
            if (novoCadastroRequestModel == null)
                return NotFound();

            if (novoCadastroRequestModel.Usuario == null)
                return NotFound();

            _authService.NovoAcessoSistema(novoCadastroRequestModel);

            return OkSuccess();
        }

        [HttpPost("logout")]
        public IActionResult Logout([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest(new { message = "Refresh token não informado" });

            _refreshTokens.TryRemove(request.RefreshToken, out _);
            return Ok(new { success = true });
        }

        [HttpPost]
        [Route("forgot-password")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email))
                return BadRequest(new { message = "Email é obrigatório" });
            try
            {
                _authService.ForgotPassword(request.Email);
                return Ok(new { message = "Codigo de verificação enviado!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("reset-password")]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.NewPassword) || string.IsNullOrEmpty(request.ResetCode))
                return BadRequest(new { message = "Email, nova senha e código são obrigatórios" });

            try
            {
                _authService.ResetPassword(request.Email, request.NewPassword, request.ResetCode);
                return Ok(new { message = "Senha alterada com sucesso!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("change-password")]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.CurrentPassword) || string.IsNullOrEmpty(request.NewPassword) || string.IsNullOrWhiteSpace(request.Email))
                return BadRequest(new { message = "Senha atual e nova senha são obrigatórios" });

            try
            {
                _authService.ChangePassword(request.Email, request.CurrentPassword, request.NewPassword);
                return Ok(new { message = "Senha alterada com sucesso!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
    }
}
