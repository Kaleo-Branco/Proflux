using Microsoft.Extensions.Configuration;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Service.Connection
{
    /// <summary>
    /// Serviço responsável por gerenciar o tenant (cliente/banco de dados) atual em cenários multi-tenant.
    /// Permite definir o tenant ativo e obter a connection string correspondente, substituindo o nome do banco conforme o tenant.
    /// </summary>
    public class CurrentTenantService : ICurrentTenantService
    {
        private readonly ISessionProvider _sessionProvider;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Injeta a sessão NHibernate e as configurações da aplicação.
        /// </summary>
        public CurrentTenantService(ISessionProvider sessionProvider, IConfiguration configuration)
        {
            _sessionProvider = sessionProvider;
            _configuration = configuration;
        }

        // Use _sessionProvider.GetSession() quando precisar da sessão NHibernate

        /// <summary>
        /// Define o tenant atual e monta a connection string específica para ele.
        /// Substitui o placeholder {TenantDB} pelo nome do tenant informado.
        /// </summary>
        /// <param name="tenantName">Nome do banco/tenant a ser utilizado.</param>
        /// <returns>True se o tenant foi definido com sucesso.</returns>
        public async Task<bool> SetTenant(string tenantName)
        {
            if (string.IsNullOrEmpty(tenantName))
                throw new Exception("Tenant name is not configured.");

            // Armazena o nome do tenant
            TenantName = tenantName;

            // Monta a connection string específica para o tenant, substituindo o placeholder
            ConnectionString = _configuration.GetConnectionString("TenantConnection")
                .Replace("{TenantDB}", tenantName);

            return true;
        }

        /// <summary>
        /// Nome do tenant/banco de dados atualmente em uso.
        /// </summary>
        public string TenantName { get; set; }

        /// <summary>
        /// Connection string específica do tenant atual.
        /// </summary>
        public string ConnectionString { get; set; }
    }
}
