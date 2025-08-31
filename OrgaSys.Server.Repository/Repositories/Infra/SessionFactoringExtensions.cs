using NHibernate;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    /// <summary>
    /// Métodos de extensão para ISessionFactory, facilitando o gerenciamento do ciclo de vida da sessão NHibernate
    /// e operações de transação. Centraliza boas práticas para uso em aplicações web (ex: por request).
    /// </summary>
    public static class SessionFactoringExtensions
    {
        /// <summary>
        /// Obtém a sessão atual associada ao contexto. Se não houver sessão vinculada, faz o bind e cria uma nova sessão.
        /// Garante que cada contexto (ex: request) tenha sua própria sessão.
        /// </summary>
        public static ISession CurrentSession(this ISessionFactory sessionFactory)
        {
            if (!LazySessionContext.HasBind(sessionFactory))
            {
                LazySessionContext.Bind(new Lazy<ISession>(sessionFactory.OpenSession), sessionFactory);
            }

            return sessionFactory.GetCurrentSession();
        }

        /// <summary>
        /// Verifica se já existe uma sessão associada ao contexto atual para a session factory informada.
        /// </summary>
        public static bool IsSessionInContext(this ISessionFactory sessionFactory)
        {
            return LazySessionContext.HasBind(sessionFactory);
        }

        /// <summary>
        /// Remove e descarta a sessão associada ao contexto atual, se existir e estiver aberta.
        /// Deve ser chamada ao final do ciclo de vida do contexto (ex: fim do request).
        /// </summary>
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

        /// <summary>
        /// Inicia uma nova transação na sessão atual.
        /// </summary>
        public static void BeginTransaction(this ISessionFactory sessionFactory)
        {
            sessionFactory.CurrentSession().BeginTransaction();
        }

        /// <summary>
        /// Obtém a transação atual da sessão.
        /// </summary>
        public static ITransaction CurrenTransaction(this ISessionFactory sessionFactory)
        {
            return sessionFactory.CurrentSession().GetCurrentTransaction();
        }

        /// <summary>
        /// Realiza o commit da transação atual, garantindo flush se necessário.
        /// Em caso de erro, faz rollback.
        /// </summary>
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

        /// <summary>
        /// Realiza o rollback da transação atual, caso esteja ativa e já tenha sido commitada.
        /// </summary>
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
