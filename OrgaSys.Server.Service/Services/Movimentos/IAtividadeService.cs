using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IAtividadeService
    {
        IList<Atividade> ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null, bool isMostrarApenasSemUsuario = false);
        IList<AtividadeDashboard> ObterResumoAtividadesPorMes(int empresaId, int? usuarioResponsavelId = null, DateTime? dataInicio = null, DateTime? dataFinal = null);
        void Salvar(int usuarioId, Atividade atividade);
        void Salvar(Atividade atividade);
        void Salvar(IList<Atividade> atividades);
        void MoverAtividade(int usuarioId, int atividadeId, int toColumnId, int newIndex);
        IList<Atividade> ObterAtividadesPorColuna(int empresaId, int colunaId);
        Atividade ObterPorId(int atividadeId);
        void ExcluirAtividadeReordenada(int usuarioId, int atividadeId);
    }
}
