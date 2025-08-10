using NHibernate;

public interface ISessionProvider
{
    ISession GetSession();
}
