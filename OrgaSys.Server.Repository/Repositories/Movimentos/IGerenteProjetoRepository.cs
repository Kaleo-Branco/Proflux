using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public interface IGerenteProjetoRepository : IRepository<GerenteProjeto>
    {
        bool IsUsuarioGerenteProjeto(int usuarioId, int empresaId);
    }
}
