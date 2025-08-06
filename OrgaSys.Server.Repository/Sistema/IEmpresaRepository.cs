using OrgaySys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Sistema
{
    public interface IEmpresaRepository
    {
        Empresa GetById(int empresaId);
    }
}
