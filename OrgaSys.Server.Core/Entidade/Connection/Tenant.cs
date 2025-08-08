using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaySys.Server.Core.Entidade.Connection
{
    public class Tenant
    {
        public virtual string Id { get; set; }
        public virtual string Name { get; set; }
        public virtual string ConnectionString { get; set; }
    }
}
