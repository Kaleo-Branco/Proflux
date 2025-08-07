using NHibernate;
using NHibernate.Context;
using NHibernate.Engine;
using System.Threading;
using System;
using System.Collections.Generic;

namespace OrgaSys.Server.Repository.Infra;

public class LazySessionContext : ICurrentSessionContext
{
    private readonly ISessionFactoryImplementor factory;
    private const string CurrentSessionContextKey = "NHibernateCurrentSession";
    private static readonly AsyncLocal<IDictionary<ISessionFactory, Lazy<ISession>>> asyncLocalSessionMap = new();

    public LazySessionContext(ISessionFactoryImplementor factory)
    {
        this.factory = factory;
    }

    public ISession CurrentSession()
    {
        var currentFactoryMap = GetCurrentFactoryMap();
        if (currentFactoryMap == null || !currentFactoryMap.TryGetValue(factory, out var value))
            return null;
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
        var currentFactoryMap = GetCurrentFactoryMap();
        if (!currentFactoryMap.ContainsKey(sessionFactory))
            return null;

        var lazy = currentFactoryMap[sessionFactory];
        currentFactoryMap[sessionFactory] = null;
        if (lazy == null || !lazy.IsValueCreated)
            return null;

        return lazy.Value;
    }

    private static IDictionary<ISessionFactory, Lazy<ISession>> GetCurrentFactoryMap()
    {
        var httpContext = AspNetCoreHttpContext.Current;
        IDictionary<ISessionFactory, Lazy<ISession>> dictionary;

        if (httpContext == null)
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
            if (!httpContext.Items.ContainsKey(CurrentSessionContextKey))
            {
                dictionary = new Dictionary<ISessionFactory, Lazy<ISession>>();
                httpContext.Items[CurrentSessionContextKey] = dictionary;
            }
            else
            {
                dictionary = (IDictionary<ISessionFactory, Lazy<ISession>>)httpContext.Items[CurrentSessionContextKey];
            }
        }

        return dictionary;
    }
}
