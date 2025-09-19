using NHibernate;
using NHibernate.Criterion;
using NHibernate.Transform;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class PermissaoRepository : NHibernateRepositorio<Permissao>, IPermissaoRepository
    {
        private readonly IEmpresaRepository _empresaRepositorio;

        public PermissaoRepository(ISessionProvider sessionProvider, IEmpresaRepository empresaRepositorio) : base(sessionProvider)
        {
            _empresaRepositorio = empresaRepositorio;
        }
        public IList<Permissao> BuscaPermissaoMenu(DetachedCriteria permissaoGrupoSubquery, int idEmpresa)
        {
            try
            {
                Permissao permissaoAlias = null;

#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

                return Session.QueryOver(() => permissaoAlias)
                                    .Where(Restrictions.Disjunction()
                                                    .Add(Subqueries.Exists(permissaoGrupoSubquery))
                                    )
                                    .Fetch(SelectMode.Skip, p => p.FilhosPermissao)
                                    .AndRestrictionOn(p => p.TipoPermissao).Not.IsIn(new[] { TipoPermissao.Campo, TipoPermissao.Crud })
                        //.AndRestrictionOn(p => p.ViewUrl).IsNotNull
                        .OrderBy(p => p.Ordem).Asc.List();

#pragma warning restore CS8619 // Nullability of reference types in value doesn't match target type.

                // Se não for admin, filtra permissões exclusivas de admin ( AINDA A SER FEITO )
                //if (!_currentContext.IsAdmin)
                //    query.And(p => !p.IsApenasAdmin);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar permissões do menu", ex);
            }
        }

        public IList<Permissao> BuscaPermissaoDistinctPorUsuario(int usuarioId, int empresaId, bool isAdmin)
        {
            try
            {
                // 1) Obter os IDs dos grupos do usuário
                var grupoIds = Session.Query<Usuario>()
                                        .Where(u => u.Id == usuarioId)
                                        .SelectMany(u => u.Grupos.Select(g => g.Id))
                                        .Distinct()
                                        .ToList();

                if (grupoIds.Count == 0)
                    return new List<Permissao>();

                // 2) Buscar permissões via PermissaoGrupo filtrando por empresa e grupos do usuário
                var permissoesQuery = Session.Query<PermissaoGrupo>()
                                                .Where(pg => pg.Empresa.Id == empresaId && grupoIds.Contains(pg.Grupo.Id))
                                                .Select(pg => pg.Permissao);

                if (!isAdmin)
                    permissoesQuery = permissoesQuery.Where(p => !p.IsApenasAdmin);

                // 3) Distinct por Id e ordenar
                var permissoes = permissoesQuery
                    .ToList()
                    .GroupBy(p => p.Id)
                    .Select(g => g.First())
                    .OrderBy(p => p.Ordem)
                    .ToList();

                return permissoes;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar permissões do menu (distinct por usuário)", ex);
            }
        }

        public IEnumerable<Permissao> GetAllPermissoes()
        {
            try
            {
                var queryOver = Session.QueryOver<Permissao>()
                                .Where(Restrictions.Disjunction()
                                    .Add(Restrictions.IsNull(Projections.Property<Permissao>(p => p.Empresa.Id))));

                queryOver.And(p => !p.IsApenasAdmin);

                return queryOver.OrderBy(p => p.Ordem).Asc
                                .List();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar todas as permissões para novo grupo", ex);
            }
        }

        public IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId)
        {
            try
            {
                PermissaoSelectModel permissaoSelectModelAlias = null;

                return Session.QueryOver<PermissaoGrupo>()
                            .Where(x => x.Empresa.Id == empresaId)
                            .And(x => x.Grupo.Id == grupoId)
                            .SelectList(list => list
                                .Select(pu => pu.Permissao.Id).WithAlias(() => permissaoSelectModelAlias.IdPermissao)
                                .Select(pu => pu.Valor).WithAlias(() => permissaoSelectModelAlias.Valor)
                            )
                            .TransformUsing(Transformers.AliasToBean<PermissaoSelectModel>())
                            .List<PermissaoSelectModel>();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar permissões por grupo", ex);
            }
        }

        public IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId)
        {
                var queryOver = Session.QueryOver<Permissao>()
                .Where(Restrictions.Disjunction()
                            .Add(Restrictions.IsNull(Projections.Property<Permissao>(p => p.Empresa.Id)))
                            .Add(Restrictions.Eq(Projections.Property<Permissao>(p => p.Empresa.Id), empresaId)));

                return queryOver.OrderBy(p => p.Ordem).Asc
                                .List();
        }
    }
}
