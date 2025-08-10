using OrgaySys.Server.Core.Entidade.Sistema;
using Microsoft.Extensions.Configuration;
using OrgaySys.Server.Core.Infra;
using OrgaySys.Server.Core.Model.Authorization;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Sistema
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEmpresaService _empresaService;
        private readonly IConfiguration _configuration;
        public UsuarioService(IUsuarioRepository usuarioRepository, IEmpresaService empresaService, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _empresaService = empresaService;
            _configuration = configuration;
        }

        public Usuario GetById(int usuarioId)
        {
            return _usuarioRepository.ObterPorId(usuarioId);
        }

        public LoginModel Login(string email, string password)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Email e senha devem ser informados.");

            Usuario usuario = _usuarioRepository.ValidaUsuarioEmailSenha(email, password);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            var empresa = _empresaService.GetById(usuario.Empresa.Id);

            if (empresa == null)
                throw new UnauthorizedAccessException("Organização não encontrada.");

            var tenantName = empresa.TenantName;

            if (string.IsNullOrEmpty(tenantName))
                throw new FactoringException("Banco tenant não foi configurado para essa organização.");

            var tenantConnectionString = _configuration.GetConnectionString("TenantConnection")
                                                        .Replace("{TenantDB}", tenantName);

            if (string.IsNullOrEmpty(tenantConnectionString))
                throw new FactoringException("String de conexão do banco tenant não foi configurada.");

            return new LoginModel
            {
                Usuario = usuario,
                Empresa = empresa,
                ConnectionString = tenantConnectionString,
                TenantName = tenantName
            };
        }
    }
}
