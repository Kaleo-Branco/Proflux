using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IOrganizacaoService
    {
        Organizacao GetById(int organizacaoId);
    }
}
