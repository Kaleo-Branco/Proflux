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
    }
}
