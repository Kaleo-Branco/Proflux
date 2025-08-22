using NHibernate;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class PermissaoRepository : IPermissaoRepository
    {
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
    }
}
