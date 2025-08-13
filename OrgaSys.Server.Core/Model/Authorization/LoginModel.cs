using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Authorization
{
    public class LoginModel
    {
        public Usuario Usuario;
        public Empresa Empresa;
        public string ConnectionString;
        public string TenantName;
    }
}
