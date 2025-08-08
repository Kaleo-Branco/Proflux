using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Service.Connection;
using OrgaSys.Server.Service.Services.Movimentos;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Core.Infra;

namespace OrgaSys.Server.Controllers.SimpleAuthorization
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProjetoService _projetoService;

        public AuthController(IUsuarioService usuarioService, IProjetoService projetoService)
        {
            _usuarioService = usuarioService;
            _projetoService = projetoService;
        }

        [HttpPost(Name = "login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var loginModel = _usuarioService.Login(request.Email, request.Password);

            // Configure the tenant service
            //var currentTenantService = HttpContext.RequestServices.GetRequiredService<ICurrentTenantService>();
            //currentTenantService.TenantName = loginModel.TenantName;
            //currentTenantService.ConnectionString = loginModel.ConnectionString;

            // Configure the SessionFactory for the tenant database
            // Configure the SessionFactory for the tenant database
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

            var listaProjetos = _projetoService.GetAllProjetos();

            return Ok(new
            {
                Usuario = loginModel.Usuario.Id,
                Empresa = loginModel.Empresa.Id,
                TenantName = loginModel.TenantName,
                ConnectionString = loginModel.ConnectionString
            });
        }

        private IActionResult Ok(object value)
        {
            return new OkObjectResult(new { value });
        }

        [HttpGet(Name = "teste")]
        public IActionResult Test()
        {
            var listaProjetos = _projetoService.GetAllProjetos();

            return Ok(listaProjetos);
        }

        //private string GenerateJwtToken(string username)
        //{
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //
        //    var claims = new[]
        //    {
        //        new Claim(ClaimTypes.Name, username)
        //    };
        //
        //    var token = new JwtSecurityToken(
        //        _configuration["Jwt:Issuer"],
        //        _configuration["Jwt:Issuer"],
        //        claims,
        //        expires: DateTime.Now.AddHours(1),
        //        signingCredentials: creds);
        //
        //    return new JwtSecurityTokenHandler().WriteToken(token);
        //}
    }
}
