using NHibernate;
using OrgaySys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Repository.Repositories.Infra;

public class NHibernateRepositorio<TEntity> : IRepository<TEntity> where TEntity : class, IEntidadeBase
{
    protected readonly ISessionProvider _sessionProvider;

    public NHibernateRepositorio(ISessionProvider sessionProvider)
    {
        _sessionProvider = sessionProvider;
    }

    public ISession Session => _sessionProvider.GetSession();

    public virtual TEntity ObterPorId(int id, bool isProxy = true)
    {
        // Se isProxy for true, pode usar Load (proxy), senão Get (consulta direta)
        return isProxy
            ? Session.Load<TEntity>(id)
            : Session.Get<TEntity>(id);
    }
}

