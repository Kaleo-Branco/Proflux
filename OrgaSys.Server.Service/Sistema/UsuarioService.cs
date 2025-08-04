using OrgaSys.Server.Repository.Sistema;
using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using Microsoft.Extensions.Configuration;
using OrgaySys.Server.Core.Infra;
using OrgaySys.Server.Core.Model.Authorization;

namespace OrgaSys.Server.Service.Sistema
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IOrganizacaoService _organizacaoService;
        private readonly IConfiguration _configuration;
        public UsuarioService(IUsuarioRepository usuarioRepository, IOrganizacaoService organizacaoService, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _organizacaoService = organizacaoService;
            _configuration = configuration;
        }

        public LoginModel Login(string email, string password)
        {
            if(string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                throw new ArgumentException("Email e senha devem ser informados.");

            Usuario usuario = _usuarioRepository.ValidaUsuarioEmailSenha(email, password);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            var organizacao = _organizacaoService.GetById(usuario.OrganizacaoId);

            if (organizacao == null)
                throw new UnauthorizedAccessException("Organização não encontrada.");

            var tenantName = organizacao.TenantName;

            if (string.IsNullOrEmpty(tenantName))
                throw new FactoringException("Banco tenant não foi configurado para essa organização.");

            var tenantConnectionString = _configuration.GetConnectionString("TenantConnection")
                                                        .Replace("{TenantDB}", tenantName);

            if (string.IsNullOrEmpty(tenantConnectionString))
                throw new FactoringException("String de conexão do banco tenant não foi configurada.");

            return new LoginModel
            {
                Usuario = usuario,
                Organizacao = organizacao,
                ConnectionString = tenantConnectionString,
                TenantName = tenantName
            };
        }
    }
}
