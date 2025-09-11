using NHibernate;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using System.Reflection;
using ISession = NHibernate.ISession;

namespace OrgaSys.Server.Infra;
/// <summary>
/// Responsável por fornecer sessões NHibernate de acordo com o contexto atual do usuário
/// e/ou o tipo de entidade, suportando múltiplos bancos (multi-tenant).
/// </summary>
public class SessionProvider : ISessionProvider
{
    private readonly CurrentContext _currentContext;

    /// <summary>
    /// Recebe o provedor de contexto atual para acessar informações do usuário e tenant.
    /// </summary>
    public SessionProvider(ICurrentContextProvider contextProvider)
    {
        _currentContext = contextProvider.CurrentContext;
    }

    /// <summary>
    /// Obtém uma sessão NHibernate baseada no contexto do usuário.
    /// Se houver um tenant definido, utiliza a session factory do tenant; caso contrário, a padrão.
    /// </summary>
    public ISession GetSession()
    {
        // Define o nome da session factory conforme o tenant do contexto
        var sessionFactoryName = !string.IsNullOrEmpty(_currentContext.CurrentTenantName) ? "tenant" : "default";
        var sessionFactory = SessionFactoryContainer.Current.GetByName(sessionFactoryName);
        return sessionFactory.GetCurrentSession();
    }

    /// <summary>
    /// Obtém uma sessão NHibernate específica para o tipo de entidade informado.
    /// Decide entre o banco padrão ou de tenant conforme o atributo de mapeamento da entidade.
    /// </summary>
    public ISession GetSessionForEntity<TEntity>()
    {
        var dbType = GetDatabaseTypeForEntity(typeof(TEntity));
        var sessionFactoryName = dbType == DatabaseType.Tenant ? "tenant" : "default";
        var sessionFactory = SessionFactoryContainer.Current.GetByName(sessionFactoryName);

        if (!LazySessionContext.HasBind(sessionFactory))
        {
            LazySessionContext.Bind(new Lazy<ISession>(sessionFactory.OpenSession), sessionFactory);
        }
        return sessionFactory.GetCurrentSession();
    }

    /// <summary>
    /// Determina o tipo de banco (Default ou Tenant) para a entidade informada,
    /// verificando os atributos de mapeamento aplicados à classe de mapping.
    /// </summary>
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

/// <summary>
/// Enum para identificar o tipo de banco de dados utilizado.
/// </summary>
public enum DatabaseType
{
    Default,
    Tenant
}

/// <summary>
/// Atributo para marcar mappings que usam o banco padrão.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class DefaultMappingAttribute : Attribute { }

/// <summary>
/// Atributo para marcar mappings que usam o banco do tenant.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class TenantMappingAttribute : Attribute { }
