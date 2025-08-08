using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaySys.Server.Core.Model.Authorization
{
    public class LoginModel
    {
        public Usuario Usuario;
        public Empresa Empresa;
        public string ConnectionString;
        public string TenantName;
    }
}
