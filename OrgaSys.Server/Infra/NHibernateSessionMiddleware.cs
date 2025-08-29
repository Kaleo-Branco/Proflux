using NHibernate;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Threading.Tasks;

public class NHibernateSessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ISessionFactory _sessionFactory;

    public NHibernateSessionMiddleware(RequestDelegate next, ISessionFactory sessionFactory)
    {
        _next = next;
        _sessionFactory = sessionFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Faz o bind da sessão no início do request
            LazySessionContext.Bind(new Lazy<NHibernate.ISession>(() => _sessionFactory.OpenSession()), _sessionFactory);

            await _next(context);

            // Commit se necessário
            var session = _sessionFactory.GetCurrentSession();
            if (session.Transaction != null && session.Transaction.IsActive)
                session.Transaction.Commit();
        }
        finally
        {
            // Unbind e dispose ao final do request
            var session = LazySessionContext.Unbind(_sessionFactory);
            session?.Dispose();
        }
    }
}