using NHibernate;
using System.Collections.Generic;
using System.Linq;

namespace OrgaSys.Server.Core.Infra
{
    public class SessionFactoryContainer
    {
        private static object factorySyncRoot;

        public static SessionFactoryContainer Current { get; private set; }

        internal Dictionary<string, ISessionFactory> SessionFactories { get; private set; }

        static SessionFactoryContainer()
        {
            factorySyncRoot = new object();
            lock (factorySyncRoot)
            {
                Current = new SessionFactoryContainer();
            }
        }

        private SessionFactoryContainer()
        {
            SessionFactories = new Dictionary<string, ISessionFactory>();
        }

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

        public ISessionFactory GetByName(string nameSessionFactory)
        {
            return SessionFactories[nameSessionFactory];
        }

        public bool IsContain(string sessionFactoryName)
        {
            return SessionFactories.ContainsKey(sessionFactoryName);
        }

        public IList<ISessionFactory> GetSessionFactories()
        {
            return SessionFactories.Values.ToList();
        }
    }
}
