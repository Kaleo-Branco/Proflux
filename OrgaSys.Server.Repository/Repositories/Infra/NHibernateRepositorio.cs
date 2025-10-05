using NHibernate;
using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    /// <summary>
    /// Implementação genérica de repositório usando NHibernate para operações básicas de persistência.
    /// Centraliza lógica de transação e manipulação de entidades, facilitando reutilização e manutenção.
    /// </summary>
    public class NHibernateRepositorio<TEntity> : IRepository<TEntity> where TEntity : class, IEntidadeBase
    {
        /// <summary>
        /// Provedor de sessões NHibernate, responsável por fornecer a sessão correta para a entidade.
        /// </summary>
        protected readonly ISessionProvider _sessionProvider;

        /// <summary>
        /// Injeta o provedor de sessões no repositório.
        /// </summary>
        public NHibernateRepositorio(ISessionProvider sessionProvider)
        {
            _sessionProvider = sessionProvider;
        }

        /// <summary>
        /// Obtém a sessão NHibernate apropriada para o tipo de entidade.
        /// </summary>
        public ISession Session => _sessionProvider.GetSessionForEntity<TEntity>();

        /// <summary>
        /// Executa uma função dentro de uma transação NHibernate.
        /// Se não houver transação ativa, inicia uma nova, garantindo commit ou rollback.
        /// </summary>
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

            // Se já houver transação ativa, apenas executa a função
            return func();
        }

        /// <summary>
        /// Executa uma ação dentro de uma transação NHibernate.
        /// </summary>
        protected virtual void Transact(Action action)
        {
            Transact(delegate
            {
                action();
                return false;
            });
        }

        /// <summary>
        /// Salva ou atualiza uma entidade no banco de dados.
        /// </summary>
        public void Salvar(TEntity entidade)
        {
            Salvar(new List<TEntity> { entidade });
        }

        /// <summary>
        /// Salva ou atualiza uma coleção de entidades no banco de dados.
        /// </summary>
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

        /// <summary>
        /// Exclui uma entidade do banco de dados.
        /// </summary>
        public void Excluir(TEntity entidade)
        {
            Excluir(new List<TEntity> { entidade });
        }

        /// <summary>
        /// Exclui uma coleção de entidades do banco de dados.
        /// </summary>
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

        /// <summary>
        /// Obtém uma entidade pelo seu identificador.
        /// Usa proxy (Load) por padrão para lazy loading, ou Get para busca direta.
        /// </summary>
        /// <param name="id">Identificador da entidade.</param>
        /// <param name="isProxy">Se true, usa proxy (Load); se false, busca direta (Get).</param>
        /// <returns>Entidade encontrada ou proxy.</returns>
        public TEntity ObterPorId(object id, bool isProxy = true)
        {
            if (!isProxy)
            {
                return Session.Get<TEntity>(id);
            }

            return Session.Load<TEntity>(id);
        }

        /// <summary>
        /// Obtém todos os registros da entidade.
        /// </summary>
        /// <returns>Lista de entidades.</returns>
        public IList<TEntity> ObterTodos()
        {
            return Session.Query<TEntity>().ToList();
        }

        /// <summary>
        /// Obter todos com lista ids
        /// </summary>
        /// <returns>Lista de entidades.</returns>
        public IList<TEntity> ObterPorIds(IEnumerable<int> ids)
        {
            var lista = new List<TEntity>();
            foreach (var id in ids)
            {
                var entidade = ObterPorId(id);
                if (entidade != null)
                {
                    lista.Add(entidade);
                }
            }
            return lista;
        }
    }
}

