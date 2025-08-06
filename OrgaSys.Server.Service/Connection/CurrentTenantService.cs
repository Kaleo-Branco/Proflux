using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using NHibernate.Linq;

namespace OrgaSys.Server.Service.Connection
{
    public class CurrentTenantService : ICurrentTenantService
    {
        private readonly NHibernate.ISession _session;
        private readonly IConfiguration _configuration;

        public CurrentTenantService(NHibernate.ISession session, IConfiguration configuration)
        {
            _session = session;
            _configuration = configuration;
        }

        public async Task<bool> SetTenant(string tenantName)
        {
            if (string.IsNullOrEmpty(tenantName))
            {
                throw new Exception("Tenant name is not configured.");
            }

            TenantName = tenantName;
            ConnectionString = _configuration.GetConnectionString("TenantConnection")
                .Replace("{TenantDB}", tenantName);

            return true;
        }

        public string TenantName { get; set; }
        public string ConnectionString { get; set; }
    }
}
