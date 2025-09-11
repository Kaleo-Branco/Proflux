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
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        foreach (var assembly in assemblies)
        {
            IEnumerable<Type> mappingTypes;
            try
            {
                mappingTypes = assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract);
            }
            catch (ReflectionTypeLoadException ex)
            {
                mappingTypes = ex.Types.Where(t => t != null && t.IsClass && !t.IsAbstract);
            }

            foreach (var mapping in mappingTypes)
            {
                var baseType = mapping.BaseType;
                while (baseType != null)
                {
                    if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(FluentNHibernate.Mapping.ClassMap<>))
                    {
                        var mappedEntityType = baseType.GetGenericArguments().FirstOrDefault();
                        if (mappedEntityType == entityType)
                        {
                            var customAttributes = mapping.GetCustomAttributes(false);
                            foreach (var attr in customAttributes)
                            {
                                var attrTypeName = attr.GetType().Name;
                                if (attrTypeName == nameof(DefaultMappingAttribute))
                                    return DatabaseType.Default;
                                if (attrTypeName == nameof(TenantMappingAttribute))
                                    return DatabaseType.Tenant;
                            }
                        }
                        break;
                    }
                    baseType = baseType.BaseType;
                }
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
