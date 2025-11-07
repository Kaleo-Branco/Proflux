using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public interface IAtividadeRepository : IRepository<Atividade>
    {
        IList<Atividade> ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null, bool isMostrarApenasSemUsuario = false);
        IList<AtividadeDashboard> ObterResumoAtividadesPorMes(int empresaId, int? usuarioResponsavelId = null, DateTime? dataInicio = null, DateTime? dataFinal = null);
        IList<Atividade> ObterAtividadesPorColuna(int empresaId, int colunaId);
    }
}
