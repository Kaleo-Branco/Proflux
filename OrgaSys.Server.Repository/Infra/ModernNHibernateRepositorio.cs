using NHibernate;
using NHibernate.Criterion;
using OrgaySys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace OrgaSys.Server.Repository.Infra
{
    public class ModernNHibernateRepositorio<TEntity> : IRepositorio<TEntity> where TEntity : class, IEntidadeBase
    {
        private readonly ISessionFactoryProvider _sessionFactoryProvider;
        private readonly ICurrentContext _currentContext;
        private ISession _session;

        public ModernNHibernateRepositorio(ISessionFactoryProvider sessionFactoryProvider, ICurrentContext currentContext)
        {
            _sessionFactoryProvider = sessionFactoryProvider;
            _currentContext = currentContext;
        }

        public ISession Session
        {
            get
            {
                if (_session == null || !_session.IsOpen)
                {
                    var tenantKey = DetermineTenantKey();
                    _session = _sessionFactoryProvider.OpenSession(tenantKey);
                }
                return _session;
            }
        }

        private string DetermineTenantKey()
        {
            // Lógica para determinar qual tenant usar baseado no contexto atual
            if (_currentContext?.IsAutenticado == true && !string.IsNullOrEmpty(_currentContext.ConnectionStringOrganizacao))
            {
                return "tenant";
            }
            return "default";
        }

        protected virtual TResult Transact<TResult>(Func<TResult> func)
        {
            using var transaction = Session.BeginTransaction();
            try
            {
                var result = func();
                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        protected virtual void Transact(Action action)
        {
            Transact(() =>
            {
                action();
                return true;
            });
        }

        public void Salvar(TEntity entidade)
        {
            Transact(() => Session.SaveOrUpdate(entidade));
        }

        public void Salvar(IEnumerable<TEntity> entidades)
        {
            Transact(() =>
            {
                foreach (var entidade in entidades.Where(e => e != null))
                {
                    Session.SaveOrUpdate(entidade);
                }
            });
        }

        public void Excluir(TEntity entidade)
        {
            Transact(() => Session.Delete(entidade));
        }

        public void Excluir(IEnumerable<TEntity> entidades)
        {
            Transact(() =>
            {
                foreach (var entidade in entidades.Where(e => e != null))
                {
                    Session.Delete(entidade);
                }
            });
        }

        public TEntity ObterPorId(object id, bool isProxy = true)
        {
            return isProxy ? Session.Load<TEntity>(id) : Session.Get<TEntity>(id);
        }

        public TEntity ObterPorPropriedades(params KeyValuePair<string, object>[] propriedadesParaFiltrar)
        {
            var criteria = Session.CreateCriteria(typeof(TEntity));
            foreach (var prop in propriedadesParaFiltrar)
            {
                criteria.Add(Restrictions.Eq(prop.Key, prop.Value));
            }
            return criteria.SetMaxResults(1).UniqueResult<TEntity>();
        }

        public TEntity ObterPorPropriedades(params Expression<Func<TEntity, bool>>[] expressionsPropriedadesFiltrar)
        {
            var query = Session.QueryOver<TEntity>();
            foreach (var expression in expressionsPropriedadesFiltrar)
            {
                query.Where(expression);
            }
            return query.SingleOrDefault();
        }

        public TRet ObterValorFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar)
        {
            var criteria = Session.CreateCriteria(typeof(TEntity));
            foreach (var prop in propriedadesParaFiltrar)
            {
                if (prop.Value is Array array)
                    criteria.Add(Restrictions.In(prop.Key, array.Cast<object>().ToArray()));
                else
                    criteria.Add(Restrictions.Eq(prop.Key, prop.Value));
            }
            criteria.SetProjection(Projections.Property(propriedadeRetorno));
            return criteria.UniqueResult<TRet>();
        }

        public TRet ObterValorFiltrandoPorPropriedades<TRet>(Expression<Func<TEntity, object>> propriedadeRetorno, params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar)
        {
            var query = Session.QueryOver<TEntity>();
            foreach (var expression in propriedadesParaFiltrar)
            {
                query.Where(expression);
            }
            return query.Select(propriedadeRetorno).SingleOrDefault<TRet>();
        }

        public int Contar(params KeyValuePair<string, object>[] propriedadesParaFiltrar)
        {
            var criteria = Session.CreateCriteria(typeof(TEntity));
            foreach (var prop in propriedadesParaFiltrar)
            {
                if (prop.Value is Array array)
                    criteria.Add(Restrictions.In(prop.Key, array.Cast<object>().ToArray()));
                else
                    criteria.Add(Restrictions.Eq(prop.Key, prop.Value));
            }
            criteria.SetProjection(Projections.RowCount());
            return criteria.UniqueResult<int>();
        }

        public int Contar(params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar)
        {
            var query = Session.QueryOver<TEntity>();
            foreach (var expression in propriedadesParaFiltrar)
            {
                query.Where(expression);
            }
            return query.RowCount();
        }

        public IList<TRet> ObterValoresFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar)
        {
            var criteria = Session.CreateCriteria(typeof(TEntity));
            foreach (var prop in propriedadesParaFiltrar)
            {
                if (prop.Value is Array array)
                    criteria.Add(Restrictions.In(prop.Key, array.Cast<object>().ToArray()));
                else
                    criteria.Add(Restrictions.Eq(prop.Key, prop.Value));
            }
            criteria.SetProjection(Projections.Property(propriedadeRetorno));
            return criteria.List<TRet>();
        }

        public bool IsInicializado(object entidade) => NHibernateUtil.IsInitialized(entidade);
        public void Inicializa(object entidade) => NHibernateUtil.Initialize(entidade);
        public void Refresh(object entidade) => Session.Refresh(entidade);
        public void RemoverDaSessao(object entidade) => Session.Evict(entidade);

        public void Dispose()
        {
            _session?.Dispose();
        }
    }
}