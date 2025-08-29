using NHibernate;
using OrgaSys.Server.Core.Infra;
using System.Reflection;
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
        // Mantém o método padrão para compatibilidade
        var sessionFactoryName = !string.IsNullOrEmpty(_currentContext.CurrentTenantName) ? "tenant" : "default";
        var sessionFactory = SessionFactoryContainer.Current.GetByName(sessionFactoryName);
        return sessionFactory.OpenSession();
    }

    public ISession GetSessionForEntity<TEntity>()
    {
        var dbType = GetDatabaseTypeForEntity(typeof(TEntity));
        var sessionFactoryName = dbType == DatabaseType.Tenant ? "tenant" : "default";
        var sessionFactory = SessionFactoryContainer.Current.GetByName(sessionFactoryName);
        return sessionFactory.OpenSession();
    }

    private static DatabaseType GetDatabaseTypeForEntity(Type entityType)
    {
        // Procura todos os mappings no assembly do projeto
        var mappingTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract);

        foreach (var mapping in mappingTypes)
        {
            var baseType = mapping.BaseType;
            if (baseType == null || !baseType.IsGenericType) continue;

            var mappedEntityType = baseType.GetGenericArguments().FirstOrDefault();
            if (mappedEntityType == entityType)
            {
                if (mapping.GetCustomAttributes(typeof(DefaultMappingAttribute), true).Any())
                    return DatabaseType.Default;
                if (mapping.GetCustomAttributes(typeof(TenantMappingAttribute), true).Any())
                    return DatabaseType.Tenant;
            }
        }

        return DatabaseType.Default;
    }
}

public enum DatabaseType
{
    Default,
    Tenant
}

[AttributeUsage(AttributeTargets.Class)]
public class DefaultMappingAttribute : Attribute { }

[AttributeUsage(AttributeTargets.Class)]
public class TenantMappingAttribute : Attribute { }
