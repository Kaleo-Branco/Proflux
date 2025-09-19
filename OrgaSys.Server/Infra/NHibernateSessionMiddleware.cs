using NHibernate;
using OrgaSys.Server.Repository.Repositories.Infra;
using System;
using System.Threading.Tasks;

/// <summary>
/// Middleware responsável por gerenciar o ciclo de vida da sessão NHibernate durante o processamento de uma requisição HTTP.
/// Garante que a sessão seja aberta no início do request, commitada (se necessário) e corretamente descartada ao final.
/// </summary>
public class NHibernateSessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ISessionFactory _sessionFactory;

    /// <summary>
    /// Construtor do middleware, recebe o próximo delegate do pipeline e a fábrica de sessões NHibernate.
    /// </summary>
    public NHibernateSessionMiddleware(RequestDelegate next, ISessionFactory sessionFactory)
    {
        _next = next;
        _sessionFactory = sessionFactory;
    }

    /// <summary>
    /// Método principal do middleware, executado a cada requisição HTTP.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Faz o bind da sessão NHibernate no início do request, utilizando Lazy para abrir a sessão sob demanda.
            LazySessionContext.Bind(new Lazy<NHibernate.ISession>(() => _sessionFactory.OpenSession()), _sessionFactory);

            // Chama o próximo middleware no pipeline.
            await _next(context);

            // Após o processamento, verifica se existe uma transação ativa e faz o commit.
            var session = _sessionFactory.GetCurrentSession();
            if (session.Transaction != null && session.Transaction.IsActive)
                session.Transaction.Commit();
        }
        finally
        {
            // Ao final do request, faz o unbind da sessão e libera os recursos.
            var session = LazySessionContext.Unbind(_sessionFactory);
            session?.Dispose();
        }
    }
}