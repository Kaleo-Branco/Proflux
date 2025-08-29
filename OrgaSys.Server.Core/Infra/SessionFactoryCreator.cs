using NHibernate;
using OrgaSys.Server.Core.Infra;
using System;
using System.Linq;
using System.Reflection;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate.Tool.hbm2ddl;
using static OrgaSys.Server.Core.Infra.CustomForeignKeyConvention;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Core.Infra
{
    public class SessionFactoryCreator
    {
        public static ISessionFactory BuildSessionFactory(string sessionFactoringName, string connectionString)
        {
            try
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
                }

                var sessionFactory = Fluently.Configure()
                    .Database(MsSqlConfiguration.MsSql2012.ConnectionString(connectionString))
                    .CurrentSessionContext<LazySessionContext>() // <-- ADICIONE ESTA LINHA!
                    .Mappings(cfg =>
                    {
                        if (sessionFactoringName.Equals("default"))       
                            AddMappingByAttribute(cfg.FluentMappings, typeof(DefaultMappingAttribute));                        
                        else                        
                            AddMappingByAttribute(cfg.FluentMappings, typeof(TenantMappingAttribute));                        

                        cfg.FluentMappings
                            .Conventions.Add(typeof(CustomForeignKeyConvention))
                            .Conventions.Add(typeof(CustomReferenceConvention))
                            .Conventions.Add(typeof(CustomStringPropertyConvention));
                    })
                    .ExposeConfiguration(cfg =>
                    {
                        // Log the configuration for debugging
                        Console.WriteLine("NHibernate Configuration:");
                        Console.WriteLine(cfg.Properties["connection.connection_string"]);

                        new SchemaUpdate(cfg).Execute(false, true);
                    })
                    .BuildSessionFactory();

                // Register session factory in the container
                SessionFactoryContainer.Current.Add(sessionFactoringName, sessionFactory);

                return sessionFactory;
            }
            catch (FluentConfigurationException ex)
            {
                Console.WriteLine("FluentConfigurationException: " + ex.Message);
                foreach (var reason in ex.PotentialReasons)
                {
                    Console.WriteLine("Potential Reason: " + reason);
                }
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while building the session factory: " + ex.Message);
                throw;
            }
        }

        private static void AddMappingByAttribute(FluentMappingsContainer fluentMappingsContainer, Type attributeMapping)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    // Usa apenas os tipos que foram carregados com sucesso
                    types = ex.Types.Where(t => t != null).ToArray();
                }

                foreach (var type in types)
                {
                    if (Attribute.IsDefined(type, attributeMapping))
                    {
                        fluentMappingsContainer.Add(type);
                    }
                }
            }
        }
    }
}
