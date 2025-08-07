using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra
{
    public static class KeySistema
    {
        public static class AppSettings
        {
            public const string DefaultDbName = "DefaultDbName";
        }

        public static class ConnectionStrings
        {
            public const string DefaultDb = "DefaultConnection";
            public static string GetTenantServerDb(string serverId)
            {
                return $"tenant-server-{serverId}";
            }
        }
    }
}
