using NHibernate;
using NHibernate.Context;
using NHibernate.Engine;
using System.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra;
public class LazySessionContext : ICurrentSessionContext
{
    private readonly ISessionFactoryImplementor factory;

    private const string CurrentSessionContextKey = "NHibernateCurrentSession";

    public LazySessionContext(ISessionFactoryImplementor factory)
    {
        this.factory = factory;
    }

    public ISession CurrentSession()
    {
        IDictionary<ISessionFactory, Lazy<ISession>> currentFactoryMap = GetCurrentFactoryMap();
        if (currentFactoryMap == null || !currentFactoryMap.TryGetValue(factory, out var value))
        {
            return null;
        }

        return value.Value;
    }

    public static void Bind(Lazy<ISession> sessionInitializer, ISessionFactory sessionFactory)
    {
        GetCurrentFactoryMap()[sessionFactory] = sessionInitializer;
    }

    public static bool HasBind(ISessionFactory sessionFactory)
    {
        return GetCurrentFactoryMap().ContainsKey(sessionFactory);
    }

    public static ISession Unbind(ISessionFactory sessionFactory)
    {
        IDictionary<ISessionFactory, Lazy<ISession>> currentFactoryMap = GetCurrentFactoryMap();
        if (!currentFactoryMap.ContainsKey(sessionFactory))
        {
            return null;
        }

        Lazy<ISession> lazy = currentFactoryMap[sessionFactory];
        currentFactoryMap[sessionFactory] = null;
        if (lazy == null || !lazy.IsValueCreated)
        {
            return null;
        }

        return lazy.Value;
    }

    private static readonly AsyncLocal<IDictionary<ISessionFactory, Lazy<ISession>>> asyncLocalSessionMap = new();
    private static IDictionary<ISessionFactory, Lazy<ISession>> GetCurrentFactoryMap()
    {
        IDictionary<ISessionFactory, Lazy<ISession>> dictionary;

        if (ReflectiveHttpContext.HttpContextCurrentGetter() == null)
        {
            dictionary = asyncLocalSessionMap.Value;
            if (dictionary == null)
            {
                dictionary = new Dictionary<ISessionFactory, Lazy<ISession>>();
                asyncLocalSessionMap.Value = dictionary;
            }
        }
        else
        {
            dictionary = (IDictionary<ISessionFactory, Lazy<ISession>>)ReflectiveHttpContext.HttpContextCurrentItems["NHibernateCurrentSession"];
            if (dictionary == null)
            {
                dictionary = new Dictionary<ISessionFactory, Lazy<ISession>>();
                ReflectiveHttpContext.HttpContextCurrentItems["NHibernateCurrentSession"] = dictionary;
            }
        }

        return dictionary;
    }
}
