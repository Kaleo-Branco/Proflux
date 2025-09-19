using NHibernate;
using NHibernate.Context;
using NHibernate.Engine;

namespace OrgaSys.Server.Repository.Repositories.Infra;

/// <summary>
/// Implementa um contexto de sessão NHibernate baseado em AsyncLocal, permitindo o gerenciamento
/// de sessões por escopo assíncrono (ex: por request em aplicações web).
/// Utiliza Lazy para inicializar a sessão sob demanda, otimizando recursos.
/// </summary>
public class LazySessionContext : ICurrentSessionContext
{
    private readonly ISessionFactoryImplementor factory;

    // Chave de contexto (não utilizada diretamente, mas pode ser útil para extensões)
    private const string CurrentSessionContextKey = "NHibernateCurrentSession";

    /// <summary>
    /// Construtor recebe a fábrica de sessões NHibernate.
    /// </summary>
    public LazySessionContext(ISessionFactoryImplementor factory)
    {
        this.factory = factory;
    }

    /// <summary>
    /// Obtém a sessão atual associada à fábrica de sessões deste contexto.
    /// Retorna null se não houver sessão vinculada.
    /// </summary>
    public ISession CurrentSession()
    {
        IDictionary<ISessionFactory, Lazy<ISession>> currentFactoryMap = GetCurrentFactoryMap();
        if (currentFactoryMap == null || !currentFactoryMap.TryGetValue(factory, out var value))
        {
            return null;
        }

        return value.Value;
    }

    /// <summary>
    /// Associa (bind) uma sessão (Lazy) ao contexto atual para a fábrica de sessões informada.
    /// Usado normalmente no início do ciclo de vida do request.
    /// </summary>
    public static void Bind(Lazy<ISession> sessionInitializer, ISessionFactory sessionFactory)
    {
        GetCurrentFactoryMap()[sessionFactory] = sessionInitializer;
    }

    /// <summary>
    /// Verifica se já existe uma sessão associada à fábrica de sessões no contexto atual.
    /// </summary>
    public static bool HasBind(ISessionFactory sessionFactory)
    {
        return GetCurrentFactoryMap().ContainsKey(sessionFactory);
    }

    /// <summary>
    /// Remove (unbind) a sessão associada à fábrica de sessões do contexto atual e retorna a instância da sessão, se criada.
    /// Usado normalmente ao final do ciclo de vida do request para liberar recursos.
    /// </summary>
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

    // Armazena o dicionário de sessões por contexto assíncrono (ex: por request HTTP)
    private static readonly AsyncLocal<IDictionary<ISessionFactory, Lazy<ISession>>> _asyncLocalSessionMap = new();

    /// <summary>
    /// Obtém o dicionário de sessões do contexto atual. Se não existir, cria um novo.
    /// Garante isolamento entre requests/threads usando AsyncLocal.
    /// </summary>
    private static IDictionary<ISessionFactory, Lazy<ISession>> GetCurrentFactoryMap()
    {
        var dictionary = _asyncLocalSessionMap.Value;
        if (dictionary == null)
        {
            dictionary = new Dictionary<ISessionFactory, Lazy<ISession>>();
            _asyncLocalSessionMap.Value = dictionary;
        }
        return dictionary;
    }
}
