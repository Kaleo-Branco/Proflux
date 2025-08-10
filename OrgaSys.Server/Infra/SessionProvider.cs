using NHibernate;
using OrgaSys.Server.Core.Infra;
using ISession = NHibernate.ISession;

namespace OrgaSys.Server.Infra;
public class SessionProvider : ISessionProvider
{
    private readonly CurrentContext _currentContext;
    public SessionProvider(ICurrentContextProvider contextProvider)
    {
        _currentContext = contextProvider.CurrentContext;
    }
    public ISession GetSession()
    {
        // Se o usuário tem um tenant, use o banco do tenant, senão use o default
        var sessionFactoryName = !string.IsNullOrEmpty(_currentContext.CurrentTenantName) ? "tenant" : "default";
        var sessionFactory = SessionFactoryContainer.Current.GetByName(sessionFactoryName);
        return sessionFactory.OpenSession();
    }
}
