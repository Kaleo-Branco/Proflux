using NHibernate;
using NHibernate.Criterion;
using NHibernate.Transform;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class PermissaoRepository : IPermissaoRepository
    {
        private readonly IEmpresaRepository _empresaRepositorio;

        public PermissaoRepository(IEmpresaRepository empresaRepositorio)
        {
            _empresaRepositorio = empresaRepositorio;
        }
        public IList<Permissao> BuscaPermissaoMenu(DetachedCriteria permissaoGrupoSubquery, int idEmpresa)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    Permissao permissaoAlias = null;

#pragma warning disable CS8619 // Nullability of reference types in value doesn't match target type.

                    return session.QueryOver(() => permissaoAlias)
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
        }

        public IList<Permissao> BuscaPermissaoDistinctPorUsuario(int usuarioId, int empresaId, bool isAdmin)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    // 1) Obter os IDs dos grupos do usuário
                    var grupoIds = session.Query<Usuario>()
                                          .Where(u => u.Id == usuarioId)
                                          .SelectMany(u => u.Grupos.Select(g => g.Id))
                                          .Distinct()
                                          .ToList();

                    if (grupoIds.Count == 0)
                        return new List<Permissao>();

                    // 2) Buscar permissões via PermissaoGrupo filtrando por empresa e grupos do usuário
                    var permissoesQuery = session.Query<PermissaoGrupo>()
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
        }

        public IEnumerable<Permissao> GetAllPermissoes()
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    var queryOver = session.QueryOver<Permissao>()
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
        }

        public IList<PermissaoGrupo> GetPermissoesByGrupoId(int grupoId, int empresaId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    return session.QueryOver<PermissaoGrupo>()
                                            .Fetch(SelectMode.Fetch, x => x.Permissao)
                                            .Where(x => x.Empresa.Id == empresaId && x.Grupo.Id == grupoId)
                                            .TransformUsing(Transformers.DistinctRootEntity)
                                            .List();
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao buscar permissões por grupo", ex);
                }
            }
        }

        public Permissao ObterPorId(int id, bool isProxy = true)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    if (isProxy)
                        return session.Load<Permissao>(id);
                    else
                        return session.Get<Permissao>(id);
                }
                catch (Exception ex)
                {
                    throw new Exception("Erro ao buscar permissão por ID", ex);
                }
            }
        }

        public IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                try
                {
                    PermissaoSelectModel permissaoSelectModelAlias = null;

                    return session.QueryOver<PermissaoGrupo>()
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
        }

        public IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            {
                var queryOver = session.QueryOver<Permissao>()
                .Where(Restrictions.Disjunction()
                            .Add(Restrictions.IsNull(Projections.Property<Permissao>(p => p.Empresa.Id)))
                            .Add(Restrictions.Eq(Projections.Property<Permissao>(p => p.Empresa.Id), empresaId)));

                var empresa = _empresaRepositorio.GetById(empresaId);

                return queryOver.OrderBy(p => p.Ordem).Asc
                                .List();
            }
        }
    }
}
