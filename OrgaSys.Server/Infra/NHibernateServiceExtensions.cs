using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NHibernate;
using OrgaSys.Server.Repository.Infra;

namespace OrgaSys.Server.Infra
{
    public static class NHibernateServiceExtensions
    {
        public static IServiceCollection AddNHibernate(this IServiceCollection services, Action<NHibernateOptions> configureOptions)
        {
            services.Configure(configureOptions);
            
            services.AddSingleton<ISessionFactoryProvider, SessionFactoryProvider>();
            services.AddScoped(typeof(IRepositorio<>), typeof(ModernNHibernateRepositorio<>));
            
            // Registrar o session factory padrão
            services.AddSingleton<ISessionFactory>(provider =>
            {
                var sessionFactoryProvider = provider.GetRequiredService<ISessionFactoryProvider>();
                return sessionFactoryProvider.GetSessionFactory("default");
            });

            // Registrar ISession como scoped
            services.AddScoped<NHibernate.ISession>(provider =>
            {
                var sessionFactoryProvider = provider.GetRequiredService<ISessionFactoryProvider>();
                return sessionFactoryProvider.OpenSession("default");
            });

            return services;
        }
    }
}