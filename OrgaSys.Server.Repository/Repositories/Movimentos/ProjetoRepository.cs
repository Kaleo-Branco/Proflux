using FluentNHibernate.Utils;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using OrgaSys.Server.Repository.Repositories.Sistema;
using System.Data.SqlTypes;
using System.Linq;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ProjetoRepository : NHibernateRepositorio<Projeto>, IProjetoRepository
    {
        private readonly IGrupoRepository _grupoRepository;
        public ProjetoRepository(ISessionProvider sessionProvider, IGrupoRepository grupoRepository) : base(sessionProvider)
        {
            _grupoRepository = grupoRepository;
        }
        public IList<Projeto> ObterTodos(int empresaId, Usuario usuario, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null)
        {
            // Alias para uso em subqueries
            Projeto projetoAlias = null;
            ParticipanteProjeto participanteAlias = null;
            GerenteProjeto gerenteAlias = null;

            // Base query sobre projetos da empresa
            var query = Session.QueryOver<Projeto>(() => projetoAlias)
                .Where(() => projetoAlias.EmpresaId == empresaId);

            // filtro de nome
            if (!string.IsNullOrEmpty(nomeProjeto))
                query.AndRestrictionOn(() => projetoAlias.Titulo).IsLike(nomeProjeto, NHibernate.Criterion.MatchMode.Anywhere);

            // filtro de situação
            switch (situacaoProjeto)
            {
                case SituacaoProjeto.EmAndamento:
                    query.And(() => projetoAlias.Situacao == SituacaoProjeto.EmAndamento);
                    break;
                case SituacaoProjeto.Concluido:
                    query.And(() => projetoAlias.Situacao == SituacaoProjeto.Concluido);
                    break;
                case SituacaoProjeto.Pausado:
                    query.And(() => projetoAlias.Situacao == SituacaoProjeto.Pausado);
                    break;
                case SituacaoProjeto.Cancelado:
                    query.And(() => projetoAlias.Situacao == SituacaoProjeto.Cancelado);
                    break;
            }

            // filtro por datas
            if (dataInicio.HasValue && dataFinal.HasValue)
            {
                query.AndRestrictionOn(() => projetoAlias.DataCriacao)
                    .IsBetween(dataInicio).And(dataFinal);
            }
            else if (dataInicio.HasValue)
            {
                query.And(() => projetoAlias.DataCriacao >= dataInicio.Value);
            }
            else if (dataFinal.HasValue)
            {
                query.And(() => projetoAlias.DataCriacao <= dataFinal.Value);
            }

            // Se usuário não informado, retorna lista filtrada apenas por empresa/nome/situação/data
            if (usuario == null)
                return query.List();

            // Se usuário for admin, retorna todos (respeitando filtros já aplicados: empresa/nome/situação/data)
            if (usuario.IsAdmin)
                return query.List().GroupBy(p => p.Id).Select(g => g.First()).ToList();

            // coletar ids de grupos do usuário (pode ser vazia)
            var grupoIds = usuario.Grupos?.Select(g => g.Id).ToList() ?? new List<int>();

            // Subquery: participante direto (tipo Usuario)
            var participanteUsuarioSq = QueryOver.Of<ParticipanteProjeto>(() => participanteAlias)
                .Where(() => participanteAlias.TipoEntidade == TipoEntidade.Usuario)
                .And(() => participanteAlias.EntidadeId == usuario.Id)
                .And(() => participanteAlias.Projeto.Id == projetoAlias.Id)
                .Select(p => p.Id);

            // Subquery: participante por grupo (se houver grupos)
            ICriterion participanteGrupoCriterion = null;
            if (grupoIds.Any())
            {
                var participanteGrupoSq = QueryOver.Of<ParticipanteProjeto>(() => participanteAlias)
                    .Where(() => participanteAlias.TipoEntidade == TipoEntidade.GrupoPermissa)
                    .AndRestrictionOn(() => participanteAlias.EntidadeId).IsIn(grupoIds)
                    .And(() => participanteAlias.Projeto.Id == projetoAlias.Id)
                    .Select(p => p.Id);

                participanteGrupoCriterion = Subqueries.Exists(participanteGrupoSq.DetachedCriteria);
            }

            // Subquery: gerente direto (tipo Usuario)
            var gerenteUsuarioSq = QueryOver.Of<GerenteProjeto>(() => gerenteAlias)
                .Where(() => gerenteAlias.EntidadeGerente == TipoEntidade.Usuario)
                .And(() => gerenteAlias.EntidadeId == usuario.Id)
                .And(() => gerenteAlias.Projeto.Id == projetoAlias.Id)
                .Select(g => g.Id);

            // Subquery: gerente por grupo (se houver grupos)
            ICriterion gerenteGrupoCriterion = null;
            if (grupoIds.Any())
            {
                var gerenteGrupoSq = QueryOver.Of<GerenteProjeto>(() => gerenteAlias)
                    .Where(() => gerenteAlias.EntidadeGerente == TipoEntidade.GrupoPermissa)
                    .AndRestrictionOn(() => gerenteAlias.EntidadeId).IsIn(grupoIds)
                    .And(() => gerenteAlias.Projeto.Id == projetoAlias.Id)
                    .Select(g => g.Id);

                gerenteGrupoCriterion = Subqueries.Exists(gerenteGrupoSq.DetachedCriteria);
            }

            // Construir disjunção com todas as formas de permissões:
            // - usuário é criador do projeto
            // - usuário é participante direto
            // - algum grupo do usuário é participante (adicionado somente se houver grupos)
            // - usuário é gerente direto
            // - algum grupo do usuário é gerente (adicionado somente se houver grupos)
            var disjunction = Restrictions.Disjunction();
            disjunction.Add(Restrictions.Eq(Projections.Property(() => projetoAlias.UsuarioCriacaoId), usuario.Id));
            disjunction.Add(Subqueries.Exists(participanteUsuarioSq.DetachedCriteria));

            if (participanteGrupoCriterion != null)
                disjunction.Add(participanteGrupoCriterion);

            disjunction.Add(Subqueries.Exists(gerenteUsuarioSq.DetachedCriteria));

            if (gerenteGrupoCriterion != null)
                disjunction.Add(gerenteGrupoCriterion);

            query.And(disjunction);

            // Remover duplicados (por causa das subqueries/joins) e retornar
            return query.List()
                        .GroupBy(p => p.Id)
                        .Select(g => g.First())
                        .ToList();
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

            //Adiciona o id dos grupos que o usuario faz parte Usuario.Grupos
            var gruposUsuarioIds = usuario.Grupos?.Select(g => g.Id).ToList();

            if (gruposUsuarioIds != null && gruposUsuarioIds.Any())
            {
                gruposResponsavelIds.AddRange(gruposUsuarioIds);
                gruposResponsavelIds = gruposResponsavelIds.Distinct().ToList();
            }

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
