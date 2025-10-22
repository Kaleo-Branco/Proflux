using FluentNHibernate.Utils;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;
using System.Data.SqlTypes;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ProjetoRepository : NHibernateRepositorio<Projeto>, IProjetoRepository
    {
        private readonly IGrupoRepository _grupoRepository;
        public ProjetoRepository(ISessionProvider sessionProvider, IGrupoRepository grupoRepository) : base(sessionProvider)
        {
            _grupoRepository = grupoRepository;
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

        public IList<Projeto> ObterProjetosDoUsuario(Usuario usuario, string? nomeProjeto, DateTime? dataInicio, DateTime? dataFinal)
        {
            ParticipanteProjeto participanteProjetoAlias = null;
            Projeto projetoAlias = null;

            // Coleta os IDs dos grupos do usuário
            var grupoIds = usuario.Grupos?.Select(g => g.Id).ToList() ?? new List<int>();

            var query = Session.QueryOver(() => projetoAlias)
                .JoinAlias(() => projetoAlias.Participantes, () => participanteProjetoAlias)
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

            if (!string.IsNullOrEmpty(nomeProjeto))
            {
                query.AndRestrictionOn(() => projetoAlias.Titulo).IsLike(nomeProjeto, MatchMode.Anywhere);
            }

            if (dataInicio.HasValue && dataFinal.HasValue)
            {
                query.AndRestrictionOn(() => projetoAlias.DataCriacao).IsBetween(dataInicio.Value).And(dataFinal.Value);
            }
            else if (dataInicio.HasValue)
            {
                query.And(() => projetoAlias.DataCriacao >= dataInicio.Value);
            }
            else if (dataFinal.HasValue)
            {
                query.And(() => projetoAlias.DataCriacao <= dataFinal.Value);
            }

            return query.List().GroupBy(p => p.Id).Select(g => g.First()).ToList();
        }

        public IList<Projeto> GetProjetosForGerencia(Usuario usuario, int empresaId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataProjeto? tipoDataProjeto = null, SituacaoProjeto? situacaoProjeto = null)
        {
            GerenteProjeto gerenteProjetoAlias = null;
            Grupo grupoAlias = null;

            // Coleta os IDs dos grupos onde o usuário é responsável
            var gruposResponsavelIds = _grupoRepository.GetGruposIdsPorGerente(usuario.Id, empresaId);

            var query = Session.QueryOver<Projeto>()
                .Where(p => p.EmpresaId == empresaId)
                .JoinAlias(p => p.Gerentes, () => gerenteProjetoAlias);

            // Filtro: usuário gerente
            var usuarioGerenteCriterion = Restrictions.And(
                Restrictions.Eq(Projections.Property(() => gerenteProjetoAlias.EntidadeGerente), TipoEntidade.Usuario),
                Restrictions.Eq(Projections.Property(() => gerenteProjetoAlias.EntidadeId), usuario.Id)
            );

            // Filtro: grupos onde usuário é responsável
            var grupoGerenteCriterion = gruposResponsavelIds.Any()
                ? Restrictions.And(
                    Restrictions.Eq(Projections.Property(() => gerenteProjetoAlias.EntidadeGerente), TipoEntidade.GrupoPermissa),
                    Restrictions.In(Projections.Property(() => gerenteProjetoAlias.EntidadeId), gruposResponsavelIds)
                )
                : Restrictions.Eq(Projections.Property(() => gerenteProjetoAlias.EntidadeId), -1);

            query.Where(
                Restrictions.Disjunction()
                    .Add(usuarioGerenteCriterion)
                    .Add(grupoGerenteCriterion)
            );

            if (!string.IsNullOrEmpty(buscarPor))
            {
                query.AndRestrictionOn(p => p.Titulo).IsLike(buscarPor, MatchMode.Anywhere);
            }

            if (dataInicio.HasValue || dataFim.HasValue)
            {
                var minDate = dataInicio ?? SqlDateTime.MinValue.Value;
                var maxDate = dataFim ?? SqlDateTime.MaxValue.Value;

                switch (tipoDataProjeto.Value)
                {
                    case TipoDataProjeto.DataCriacao:
                        query.AndRestrictionOn(p => p.DataCriacao).IsBetween(minDate).And(maxDate);
                        break;
                    case TipoDataProjeto.DataInicio:
                        query.AndRestrictionOn(p => p.DataInicio).IsBetween(minDate).And(maxDate);
                        break;
                    case TipoDataProjeto.DataConclusao:
                        query.AndRestrictionOn(p => p.DataConclusao).IsBetween(minDate).And(maxDate);
                        break;
                    default:
                        query.AndRestrictionOn(p => p.DataCriacao).IsBetween(minDate).And(maxDate);
                        break;
                }
            }

            if (situacaoProjeto.HasValue)
            {
                query.And(p => p.Situacao == situacaoProjeto.Value);
            }

            // Remove duplicidade de projetos
            return query.List().GroupBy(p => p.Id).Select(g => g.First()).ToList();
        }
    }
}
