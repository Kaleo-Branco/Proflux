using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Infra;
using OrgaSys.Server.Service.Connection;
using OrgaSys.Server.Service.Movimentos;
using OrgaSys.Server.Service.Sistema;
using OrgaySys.Server.Repository.Infra;

namespace OrgaSys.Server.Controllers.SimpleAuthorization
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IProjetoService _projetoService;
        private readonly IConfiguration _configuration;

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
            var currentTenantService = HttpContext.RequestServices.GetRequiredService<ICurrentTenantService>();
            currentTenantService.TenantName = loginModel.TenantName;
            currentTenantService.ConnectionString = loginModel.ConnectionString;

            // Popule o contexto do usuário autenticado
            var currentContext = HttpContext.RequestServices.GetRequiredService<ICurrentContext>();
            currentContext.CurrentUsuarioId = loginModel.Usuario.Id;
            currentContext.CurrentEmpresaId = loginModel.Empresa.Id;
            currentContext.NomeUsuario = loginModel.Usuario.Nome;
            currentContext.Email = loginModel.Usuario.Email;
            currentContext.ConnectionStringOrganizacao = loginModel.ConnectionString;
            currentContext.IsAutenticado = true;

            // Configure the SessionFactory for the tenant database
            if (!SessionFactoryContainer.Current.IsContain("tenant"))
                SessionFactoryContainer.Current.Add("tenant", SessionFactoryCreator.BuildSessionFactory("tenant", loginModel.ConnectionString));

            var projetosLista = _projetoService.GetAllProjetos();

            return Ok(new
            {
                UsuarioId = loginModel.Usuario.Id,
                EmpresaId = loginModel.Empresa.Id,
                TenantName = loginModel.TenantName,
                ConnectionString = loginModel.ConnectionString
            });
        }

        private IActionResult Ok(object value)
        {
            return new OkObjectResult(value);
        }

        [HttpGet(Name = "teste")]
        public string Test()
        {
            return "API is working";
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
