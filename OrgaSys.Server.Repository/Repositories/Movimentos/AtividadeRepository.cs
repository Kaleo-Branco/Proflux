using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using System.Data;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class AtividadeRepository : NHibernateRepositorio<Atividade>, IAtividadeRepository
    {
        public AtividadeRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public IList<Atividade> ObterAtividades(int empresaId, int? projetoId = null, int? usuarioResponsavelId = null, SituacaoAtividade? situacaoAtividade = null, DateTime? dataInicio = null, DateTime? dataFinal = null, TipoDataGerencia? tipoDataGerencia = null)
        {
            try
            {
                var query = Session.QueryOver<Atividade>()
                                   .Where(a => a.EmpresaId == empresaId);

                if (projetoId.HasValue)
                {
                    query.And(a => a.Projeto.Id == projetoId);
                }

                if (usuarioResponsavelId.HasValue)
                {
                    query.And(a => a.UsuarioResponsavel == usuarioResponsavelId);
                }

                if (situacaoAtividade.HasValue)
                {
                    query.And(a => a.Situacao == situacaoAtividade);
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
    }
}
