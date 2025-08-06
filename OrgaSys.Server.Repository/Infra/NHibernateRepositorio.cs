using NHibernate;
using NHibernate.Criterion;
using OrgaySys.Server.Core.Entidade.Utility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Infra;

public class NHibernateRepositorio<TEntity> : IRepositorio<TEntity> where TEntity : class, IEntidadeBase
{
    private readonly ISessionFactory _sessionFactory;

    public ISession Session => _sessionFactory.CurrentSession();

    public NHibernateRepositorio()
    {
        _sessionFactory = SessionFactory.For<TEntity>();
    }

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

    public TEntity ObterPorPropriedades(params KeyValuePair<string, object>[] propriedadesParaFiltrar)
    {
        ICriteria criteria = Session.CreateCriteria(typeof(TEntity));
        for (int i = 0; i < propriedadesParaFiltrar.Length; i++)
        {
            KeyValuePair<string, object> keyValuePair = propriedadesParaFiltrar[i];
            criteria.Add(Restrictions.Eq(keyValuePair.Key, keyValuePair.Value));
        }

        return criteria.SetMaxResults(1).UniqueResult<TEntity>();
    }

    public TEntity ObterPorPropriedades(params Expression<Func<TEntity, bool>>[] expressionsPropriedadesFiltrar)
    {
        IQueryOver<TEntity, TEntity> queryOver = Session.QueryOver<TEntity>();
        foreach (Expression<Func<TEntity, bool>> expression in expressionsPropriedadesFiltrar)
        {
            queryOver.Where(expression);
        }

        return queryOver.SingleOrDefault();
    }

    public TRet ObterValorFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar)
    {
        ICriteria criteria = Session.CreateCriteria(typeof(TEntity));
        for (int i = 0; i < propriedadesParaFiltrar.Length; i++)
        {
            KeyValuePair<string, object> keyValuePair = propriedadesParaFiltrar[i];
            if (keyValuePair.Value is Array)
            {
                criteria.Add(Restrictions.In(keyValuePair.Key, (object[])keyValuePair.Value));
            }
            else
            {
                criteria.Add(Restrictions.Eq(keyValuePair.Key, keyValuePair.Value));
            }
        }

        criteria.SetProjection(Projections.Property(propriedadeRetorno));
        return criteria.UniqueResult<TRet>();
    }

    public TRet ObterValorFiltrandoPorPropriedades<TRet>(Expression<Func<TEntity, object>> propriedadeRetorno, params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar)
    {
        IQueryOver<TEntity, TEntity> queryOver = Session.QueryOver<TEntity>();
        foreach (Expression<Func<TEntity, bool>> expression in propriedadesParaFiltrar)
        {
            queryOver.Where(expression);
        }

        queryOver.Select(propriedadeRetorno);
        return queryOver.SingleOrDefault<TRet>();
    }

    public int Contar(params KeyValuePair<string, object>[] propriedadesParaFiltrar)
    {
        ICriteria criteria = Session.CreateCriteria(typeof(TEntity));
        for (int i = 0; i < propriedadesParaFiltrar.Length; i++)
        {
            KeyValuePair<string, object> keyValuePair = propriedadesParaFiltrar[i];
            if (keyValuePair.Value is Array)
            {
                criteria.Add(Restrictions.In(keyValuePair.Key, (object[])keyValuePair.Value));
            }
            else
            {
                criteria.Add(Restrictions.Eq(keyValuePair.Key, keyValuePair.Value));
            }
        }

        criteria.SetProjection(Projections.RowCount());
        return criteria.UniqueResult<int>();
    }

    public int Contar(params Expression<Func<TEntity, bool>>[] propriedadesParaFiltrar)
    {
        IQueryOver<TEntity, TEntity> queryOver = Session.QueryOver<TEntity>();
        foreach (Expression<Func<TEntity, bool>> expression in propriedadesParaFiltrar)
        {
            queryOver.Where(expression);
        }

        return queryOver.RowCount();
    }

    public IList<TRet> ObterValoresFiltrandoPorPropriedades<TRet>(string propriedadeRetorno, params KeyValuePair<string, object>[] propriedadesParaFiltrar)
    {
        ICriteria criteria = Session.CreateCriteria(typeof(TEntity));
        for (int i = 0; i < propriedadesParaFiltrar.Length; i++)
        {
            KeyValuePair<string, object> keyValuePair = propriedadesParaFiltrar[i];
            if (keyValuePair.Value is Array)
            {
                criteria.Add(Restrictions.In(keyValuePair.Key, (object[])keyValuePair.Value));
            }
            else
            {
                criteria.Add(Restrictions.Eq(keyValuePair.Key, keyValuePair.Value));
            }
        }

        criteria.SetProjection(Projections.Property(propriedadeRetorno));
        return criteria.List<TRet>();
    }

    public bool IsInicializado(object entidade)
    {
        return NHibernateUtil.IsInitialized(entidade);
    }

    public void Inicializa(object entidade)
    {
        NHibernateUtil.Initialize(entidade);
    }

    public void Refresh(object entidade)
    {
        Session.Refresh(entidade);
    }

    public void RemoverDaSessao(object entidade)
    {
        Session.Evict(entidade);
    }

    protected static string GetNamePropertyExpression(Expression<Func<TEntity, object>> exp)
    {
        MemberExpression memberExpression = exp.Body as MemberExpression;
        if (memberExpression == null)
        {
            memberExpression = ((UnaryExpression)exp.Body).Operand as MemberExpression;
        }

        return memberExpression.Member.Name;
    }
}
#if false // Decompilation log
'159' items in cache
------------------
Resolve: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\mscorlib.dll'
------------------
Resolve: 'System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'System.Core, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\System.Core.dll'
------------------
Resolve: 'NHibernate, Version=5.3.0.0, Culture=neutral, PublicKeyToken=aa95f207798dfdb4'
Found single assembly: 'NHibernate, Version=5.3.0.0, Culture=neutral, PublicKeyToken=aa95f207798dfdb4'
Load from: 'C:\Fomenti.Net\packages\NHibernate.5.3.11\lib\net461\NHibernate.dll'
------------------
Resolve: 'FluentNHibernate, Version=3.1.0.0, Culture=neutral, PublicKeyToken=8aa435e3cb308880'
Found single assembly: 'FluentNHibernate, Version=3.1.0.0, Culture=neutral, PublicKeyToken=8aa435e3cb308880'
Load from: 'C:\Fomenti.Net\packages\FluentNHibernate.3.1.0\lib\net461\FluentNHibernate.dll'
------------------
Resolve: 'System.Data, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'System.Data, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.6.2\System.Data.dll'
#endif
