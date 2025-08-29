using OrgaSys.Server.Core.Entidade.Movimentos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IProjetoService
    {
        void Salvar(Projeto projeto);
    }
}
