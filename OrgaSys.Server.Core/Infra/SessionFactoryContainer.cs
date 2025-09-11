using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace OrgaSys.Server.Core.Infra
{
    /// <summary>
    /// Container singleton responsável por gerenciar múltiplas instâncias de ISessionFactory do NHibernate.
    /// Permite registrar, recuperar e listar session factories nomeadas, facilitando cenários multi-banco ou multi-tenant.
    /// </summary>
    public class SessionFactoryContainer
    {
        // Objeto para garantir thread safety nas operações de registro
        private static object factorySyncRoot;

        /// <summary>
        /// Instância singleton do container, acessível globalmente.
        /// </summary>
        public static SessionFactoryContainer Current { get; private set; }

        /// <summary>
        /// Dicionário interno que armazena as session factories por nome.
        /// </summary>
        internal Dictionary<string, ISessionFactory> SessionFactories { get; private set; }

        /// <summary>
        /// Inicializa o singleton e o objeto de sincronização.
        /// </summary>
        static SessionFactoryContainer()
        {
            factorySyncRoot = new object();
            lock (factorySyncRoot)
            {
                Current = new SessionFactoryContainer();
            }
        }

        /// <summary>
        /// Construtor privado para garantir singleton.
        /// </summary>
        private SessionFactoryContainer()
        {
            SessionFactories = new Dictionary<string, ISessionFactory>();
        }

        /// <summary>
        /// Adiciona uma nova session factory ao container, associando-a a um nome.
        /// Se já existir, retorna a existente.
        /// </summary>
        /// <param name="name">Nome identificador da session factory.</param>
        /// <param name="sessionFactory">Instância da session factory.</param>
        /// <returns>A session factory registrada.</returns>
        public ISessionFactory Add(string name, ISessionFactory sessionFactory)
        {
            SessionFactories.TryGetValue(name, out var value);
            if (value == null)
            {
                value = sessionFactory;
                lock (factorySyncRoot)
                {
                    SessionFactories.Add(name, value);
                }
            }

            return value;
        }

        /// <summary>
        /// Recupera uma session factory pelo nome.
        /// </summary>
        /// <param name="nameSessionFactory">Nome da session factory.</param>
        /// <returns>Instância da session factory.</returns>
        public ISessionFactory GetByName(string nameSessionFactory)
        {
            return SessionFactories[nameSessionFactory];
        }

        /// <summary>
        /// Verifica se existe uma session factory registrada com o nome informado.
        /// </summary>
        /// <param name="sessionFactoryName">Nome da session factory.</param>
        /// <returns>True se existir, false caso contrário.</returns>
        public bool IsContain(string sessionFactoryName)
        {
            return SessionFactories.ContainsKey(sessionFactoryName);
        }

        /// <summary>
        /// Retorna uma lista de todas as session factories registradas.
        /// </summary>
        /// <returns>Lista de ISessionFactory.</returns>
        public IList<ISessionFactory> GetSessionFactories()
        {
            return SessionFactories.Values.ToList();
        }
    }
}
