using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public interface IProjetoRepository : IRepository<Projeto>
    {
        IList<Projeto> ObterTodos(int empresaId, Usuario usuario, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null);
        IList<Projeto> ObterProjetosDoUsuario(Usuario usuario, string? nomeProjeto, DateTime? dataInicio, DateTime? dataFinal);
        IList<Projeto> GetProjetosForGerencia(Usuario usuario, int empresaId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataProjeto? tipoDataProjeto = null, SituacaoProjeto? situacaoProjeto = null);
    }
}
