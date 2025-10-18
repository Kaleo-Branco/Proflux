using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Repository.Repositories.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class AtividadeService : IAtividadeService
    {
        private readonly IAtividadeRepository _atividadeRepository;
        public AtividadeService(IAtividadeRepository atividadeRepository)
        {
            _atividadeRepository = atividadeRepository;
        }

        public IList<Atividade>ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null, bool isMostrarApenasSemUsuario = false)
        {
            return _atividadeRepository.ObterAtividades(empresaId, projetoId, usuarioResponsavelId, situacaoAtividade, dataInicio, dataFinal, tipoDataGerencia, isMostrarApenasSemUsuario);
        }

        public IList<AtividadeDashboard> ObterResumoAtividadesPorMes(int empresaId, int? usuarioResponsavelId = null, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            return _atividadeRepository.ObterResumoAtividadesPorMes(empresaId, usuarioResponsavelId, dataInicio, dataFinal);
        }
    }
}
