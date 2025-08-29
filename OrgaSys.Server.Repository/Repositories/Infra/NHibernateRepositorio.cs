using NHibernate;
using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    public class NHibernateRepositorio<TEntity> : IRepository<TEntity> where TEntity : class, IEntidadeBase
    {
        protected readonly ISessionProvider _sessionProvider;

        public NHibernateRepositorio(ISessionProvider sessionProvider)
        {
            _sessionProvider = sessionProvider;
        }

        public ISession Session => _sessionProvider.GetSessionForEntity<TEntity>();

        protected virtual TResult Transact<TResult>(Func<TResult> func)
        {
            ITransaction currentTransaction = Session.GetCurrentTransaction();
            if (currentTransaction == null || !currentTransaction.IsActive)
            {
                using (currentTransaction = Session.BeginTransaction())
                {
                    try
                    {
                        TResult result = func();
                        currentTransaction.Commit();
                        return result;
                    }
                    catch (Exception)
                    {
                        if (currentTransaction.IsActive)
                        {
                            currentTransaction.Rollback();
                        }

                        throw;
                    }
                }
            }

            return func();
        }

        protected virtual void Transact(Action action)
        {
            Transact(delegate
            {
                action();
                return false;
            });
        }

        public void Salvar(TEntity entidade)
        {
            Salvar(new List<TEntity> { entidade });
        }

        public void Salvar(IEnumerable<TEntity> entidades)
        {
            Transact(delegate
            {
                foreach (TEntity entidade in entidades)
                {
                    if (entidade != null)
                    {
                        Session.SaveOrUpdate(entidade);
                    }
                }
            });
        }

        public void Excluir(TEntity entidade)
        {
            Excluir(new List<TEntity> { entidade });
        }

        public void Excluir(IEnumerable<TEntity> entidades)
        {
            Transact(delegate
            {
                foreach (TEntity entidade in entidades)
                {
                    if (entidade != null)
                    {
                        Session.Delete(entidade);
                    }
                }
            });
        }

        public TEntity ObterPorId(object id, bool isProxy = true)
        {
            if (!isProxy)
            {
                return Session.Get<TEntity>(id);
            }

            return Session.Load<TEntity>(id);
        }
    }
}

