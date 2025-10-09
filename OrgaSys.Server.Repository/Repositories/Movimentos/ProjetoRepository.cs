using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ProjetoRepository : NHibernateRepositorio<Projeto>, IProjetoRepository
    {
        public ProjetoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }
        public IList<Projeto> ObterTodos(int empresaId, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            var query = Session.QueryOver<Projeto>()
                .Where(x => x.EmpresaId == empresaId);

            if (!string.IsNullOrEmpty(nomeProjeto))
                query.AndRestrictionOn(x => x.Titulo).IsLike(nomeProjeto, NHibernate.Criterion.MatchMode.Anywhere);

            switch (situacaoProjeto)
            {
                case SituacaoProjeto.EmAndamento:
                    query.And(x => x.Situacao == SituacaoProjeto.EmAndamento);
                    break;
                case SituacaoProjeto.Concluido:
                    query.And(x => x.Situacao == SituacaoProjeto.Concluido);
                    break;
                case SituacaoProjeto.Pausado:
                    query.And(x => x.Situacao == SituacaoProjeto.Pausado);
                    break;
                case SituacaoProjeto.Cancelado:
                    query.And(x => x.Situacao == SituacaoProjeto.Cancelado);
                    break;
            }

            if (dataInicio.HasValue && dataFinal.HasValue)
            {
                query.AndRestrictionOn(x => x.DataCriacao)
                    .IsBetween(dataInicio).And(dataFinal);
            } 
            else if (dataInicio.HasValue)
            {
                query.And(x => x.DataCriacao >= dataInicio.Value);
            }
            else if (dataFinal.HasValue)
            {
                query.And(x => x.DataCriacao <= dataFinal.Value);
            }

            return query.List();
        }

        public IList<Projeto> ObterProjetosDoUsuario(Usuario usuario)
        {
            ParticipanteProjeto participanteProjetoAlias = null;

            // Coleta os IDs dos grupos do usuário
            var grupoIds = usuario.Grupos?.Select(g => g.Id).ToList() ?? new List<int>();

            var query = Session.QueryOver<Projeto>()
                .JoinAlias(x => x.Participantes, () => participanteProjetoAlias)
                .Where(
                    Restrictions.Disjunction()
                        // Projetos onde o usuário está vinculado diretamente
                        .Add(Restrictions.And(
                            Restrictions.Eq(Projections.Property(() => participanteProjetoAlias.TipoEntidade), TipoEntidade.Usuario),
                            Restrictions.Eq(Projections.Property(() => participanteProjetoAlias.EntidadeId), usuario.Id)
                        ))
                        // Projetos onde algum grupo do usuário está vinculado
                        .Add(
                            grupoIds.Any()
                                ? Restrictions.And(
                                    Restrictions.Eq(Projections.Property(() => participanteProjetoAlias.TipoEntidade), TipoEntidade.GrupoPermissa),
                                    Restrictions.In(Projections.Property(() => participanteProjetoAlias.EntidadeId), grupoIds)
                                )
                                : Restrictions.Eq(Projections.Property(() => participanteProjetoAlias.EntidadeId), -1)
                        )
                );

            return query.List().GroupBy(p => p.Id).Select(g => g.First()).ToList();
        }
    }
}
