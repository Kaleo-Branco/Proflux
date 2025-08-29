using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    public static class SessionFactoringExtensions
    {
        public static ISession CurrentSession(this ISessionFactory sessionFactory)
        {
            if (!LazySessionContext.HasBind(sessionFactory))
            {
                LazySessionContext.Bind(new Lazy<ISession>(sessionFactory.OpenSession), sessionFactory);
            }

            return sessionFactory.GetCurrentSession();
        }

        public static bool IsSessionInContext(this ISessionFactory sessionFactory)
        {
            return LazySessionContext.HasBind(sessionFactory);
        }

        public static void DisposeSession(this ISessionFactory sessionFactory)
        {
            if (sessionFactory != null && LazySessionContext.HasBind(sessionFactory))
            {
                ISession session = LazySessionContext.Unbind(sessionFactory);
                if (session != null && session.IsOpen)
                {
                    session.Close();
                    session.Dispose();
                }
            }
        }

        public static void BeginTransaction(this ISessionFactory sessionFactory)
        {
            sessionFactory.CurrentSession().BeginTransaction();
        }

        public static ITransaction CurrenTransaction(this ISessionFactory sessionFactory)
        {
            return sessionFactory.CurrentSession().GetCurrentTransaction();
        }

        public static void CommitTransaction(this ISessionFactory sessionFactory)
        {
            ISession session = sessionFactory.CurrentSession();
            if (session == null || !session.IsOpen)
            {
                return;
            }

            ITransaction currentTransaction = session.GetCurrentTransaction();
            if (currentTransaction == null || !currentTransaction.IsActive)
            {
                return;
            }

            if (session.FlushMode == FlushMode.Manual)
            {
                session.Flush();
            }

            try
            {
                currentTransaction.Commit();
            }
            catch (Exception)
            {
                if (currentTransaction.WasCommitted)
                {
                    currentTransaction.Rollback();
                }

                throw;
            }
        }

        public static void RollbackTransaction(this ISessionFactory sessionFactory)
        {
            ITransaction currentTransaction = sessionFactory.CurrentSession().GetCurrentTransaction();
            if (currentTransaction != null && currentTransaction.IsActive && currentTransaction.WasCommitted)
            {
                currentTransaction.Rollback();
            }
        }
    }
}
