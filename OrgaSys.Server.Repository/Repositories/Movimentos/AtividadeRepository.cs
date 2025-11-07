using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Movimentos;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class AtividadeRepository : NHibernateRepositorio<Atividade>, IAtividadeRepository
    {
        public AtividadeRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public IList<Atividade> ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null, bool isMostrarApenasSemUsuario = false)
        {
            try
            {
                var query = Session.QueryOver<Atividade>()
                                   .Where(a => a.EmpresaId == empresaId);

                if (projetoId.HasValue)
                {
                    query.And(a => a.ProjetoId == projetoId);
                }

                if (usuarioResponsavelId.HasValue)
                {
                    query.And(a => a.UsuarioResponsavelId == usuarioResponsavelId);
                }

                if (situacaoAtividade.HasValue)
                {
                    if (situacaoAtividade.Value == SituacaoAtividade.Atraso)
                    {
                        query.And(a => a.Situacao != SituacaoAtividade.Concluido);
                        query.And(a => a.DataPrazo != null && a.DataPrazo.Value < DateTime.Today);
                    }
                    else
                    {
                        query.And(a => a.Situacao == situacaoAtividade);
                    }
                }

                if (isMostrarApenasSemUsuario)
                {
                    query.And(a => a.UsuarioResponsavelId == null);
                }

                if (dataInicio.HasValue || dataFinal.HasValue)
                {
                    var dataInicioValue = dataInicio?.Date ?? System.Data.SqlTypes.SqlDateTime.MinValue.Value;
                    var dataFinalValue = dataFinal?.Date ?? System.Data.SqlTypes.SqlDateTime.MaxValue.Value;

                    switch (tipoDataGerencia)
                    {
                        case TipoDataGerencia.DataPrazo:
                            query.AndRestrictionOn(a => a.DataPrazo)
                                    .IsBetween(dataInicioValue)
                                    .And(dataFinalValue);
                            break;
                        case TipoDataGerencia.DataCriacao:
                        default:
                            query.AndRestrictionOn(a => a.DataCriacao)
                                    .IsBetween(dataInicioValue)
                                    .And(dataFinalValue);
                            break;
                    }
                }                

                return query.List();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao obter atividades. " + ex.Message);
            }
        }

        public IList<AtividadeDashboard> ObterResumoAtividadesPorMes(int empresaId, int? usuarioResponsavelId = null, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            var hoje = DateTime.Today;

            if (dataInicio == null || dataFinal == null)
            {
                dataInicio = new DateTime(hoje.Year, 1, 1);
                dataFinal = new DateTime(hoje.Year, 12, 31);
            }

            var meses = new List<DateTime>();
            var mesIter = new DateTime(dataInicio.Value.Year, dataInicio.Value.Month, 1);
            while (mesIter <= dataFinal.Value)
            {
                meses.Add(mesIter);
                mesIter = mesIter.AddMonths(1);
            }

            var query = Session.QueryOver<Atividade>()
                .Where(a => a.EmpresaId == empresaId && a.DataCriacao >= dataInicio && a.DataCriacao <= dataFinal);

            if (usuarioResponsavelId.HasValue)
                query.And(a => a.UsuarioResponsavelId == usuarioResponsavelId);

            var atividades = query.List();

            var resultado = meses
                .OrderBy(m => m)
                .Select(mes =>
                {
                    var atividadesMes = atividades.Where(a => a.DataCriacao.Month == mes.Month && a.DataCriacao.Year == mes.Year);

                    var totalTask = atividadesMes.Count();
                    var taskCompleted = atividadesMes.Count(a => a.Situacao == SituacaoAtividade.Concluido);
                    var taskLate = atividadesMes.Count(a =>
                        a.Situacao != SituacaoAtividade.Concluido &&
                        a.DataPrazo.HasValue &&
                        a.DataPrazo.Value < DateTime.Now);

                    return new AtividadeDashboard
                    {
                        Mes = mes.ToString("MMMM"),
                        Ano = mes.Year,
                        TaskCompleted = taskCompleted,
                        TaskLate = taskLate,
                        TotalTask = totalTask
                    };
                })
                .ToList();

            return resultado;
        }

        public IList<Atividade> ObterAtividadesPorColuna(int empresaId, int colunaId)
        {
            return Session.QueryOver<Atividade>()
                .Where(a => a.EmpresaId == empresaId && a.ColunaId == colunaId)
                .List();
        }
    }
}
