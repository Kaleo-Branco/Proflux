using OrgaSys.Server.Core.Entidade.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Movimentos
{
    public interface IProjetoRepository : IRepositorio<Projeto>
    {
        IList<Projeto> GetAllProjetos();
    }
}
