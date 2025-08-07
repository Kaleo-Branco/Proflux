using NHibernate;

namespace OrgaSys.Server.Repository.Infra
{
    public interface ISessionFactoryProvider
    {
        ISessionFactory GetSessionFactory(string tenantKey = "default");
        ISession OpenSession(string tenantKey = "default");
    }
}