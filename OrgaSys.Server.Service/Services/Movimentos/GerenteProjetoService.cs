using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class GerenteProjetoService : IGerenteProjetoService
    {
        public void Salvar(int empresaId, int projetoId, GerenteProjeto gerenteProjeto)
        {
            if (gerenteProjeto == null)
                throw new FactoringException("Gerenet não pode ser vazio.");

            gerenteProjeto.EmpresaId = empresaId;

            
        }
    }
}
