using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Movimentos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public void Salvar(int usuarioId, Atividade atividade)
        {
            if (atividade == null)
                throw new ArgumentNullException(nameof(atividade));

            if (usuarioId == null)
                throw new ArgumentNullException(nameof(usuarioId));

            atividade.UsuarioCriacaoId = usuarioId;
            atividade.DataCriacao = DateTime.UtcNow;

            using var transaction = _atividadeRepository.Session.BeginTransaction();
            {
                try
                {
                    _atividadeRepository.Salvar(atividade);
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
