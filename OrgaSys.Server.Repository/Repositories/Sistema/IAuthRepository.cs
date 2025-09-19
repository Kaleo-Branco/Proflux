using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IAuthRepository : IRepository<Usuario>
    {
        void SalvarNovoCadastro(Usuario usuario, Empresa empresa);
        void CreateTenantDatabase(string tenantName);
    }
}
