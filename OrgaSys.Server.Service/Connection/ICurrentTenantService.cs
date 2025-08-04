using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Connection
{
    public interface ICurrentTenantService
    {
        string TenantName { get; set; }
        Task<bool> SetTenant(string tenantDbName);
        string ConnectionString { get; set; }
    }
}
