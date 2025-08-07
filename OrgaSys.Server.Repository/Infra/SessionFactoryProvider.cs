using NHibernate;
using Microsoft.Extensions.DependencyInjection;
using OrgaSys.Server.Core.Infra;
using System.Collections.Concurrent;
using OrgaySys.Server.Repository.Infra;

namespace OrgaSys.Server.Repository.Infra
{
    public class SessionFactoryProvider : ISessionFactoryProvider
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ConcurrentDictionary<string, ISessionFactory> _sessionFactories;

        public SessionFactoryProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _sessionFactories = new ConcurrentDictionary<string, ISessionFactory>();
        }

        public ISessionFactory GetSessionFactory(string tenantKey = "default")
        {
            return _sessionFactories.GetOrAdd(tenantKey, key =>
            {
                var connectionString = GetConnectionString(key);
                return SessionFactoryCreator.BuildSessionFactory(key, connectionString);
            });
        }

        public ISession OpenSession(string tenantKey = "default")
        {
            var sessionFactory = GetSessionFactory(tenantKey);
            return sessionFactory.OpenSession();
        }

        private string GetConnectionString(string tenantKey)
        {
            using var scope = _serviceProvider.CreateScope();
            var aplicacaoService = scope.ServiceProvider.GetRequiredService<IAplicacaoService>();

            if (tenantKey == "default")
            {
                return aplicacaoService.ConnectionStringDefault;
            }

            var currentContext = scope.ServiceProvider.GetService<ICurrentContext>();
            if (currentContext?.IsAutenticado == true && !string.IsNullOrEmpty(currentContext.ConnectionStringOrganizacao))
            {
                return currentContext.ConnectionStringOrganizacao;
            }

            return aplicacaoService.ConnectionStringDefault;
        }
    }
}