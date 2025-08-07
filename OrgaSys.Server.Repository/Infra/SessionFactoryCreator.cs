using NHibernate;
using System;
using System.Linq;
using System.Reflection;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate.Tool.hbm2ddl;
using static OrgaySys.Server.Core.Infra.CustomForeignKeyConvention;
using OrgaySys.Server.Core.Infra;
using OrgaSys.Server.Repository.Infra;
using NHibernate.Cfg;

namespace OrgaySys.Server.Repository.Infra
{
    public class SessionFactoryCreator
    {
        private static string defaultNhCfgFile = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\nhdefault.cfg.xml";
        private static string tenantNhCfgFile = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\nhtenant.cfg.xml";

        public static ISessionFactory BuildSessionFactory(string sessionFactoringName, string connectionString)
        {
            try
            {
                var configuration = new Configuration();
                var config = configuration.Configure(sessionFactoringName.Equals("default") ? defaultNhCfgFile : tenantNhCfgFile);

                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
                }

                var sessionFactory = Fluently.Configure(config)
                    .Database(MsSqlConfiguration.MsSql2012.ConnectionString(connectionString))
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
                    .BuildConfiguration()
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
            // Carrega todos os assemblies atualmente carregados na AppDomain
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
                    Console.WriteLine($"Erro ao carregar tipos do assembly: {assembly.FullName}");
                    foreach (var loaderEx in ex.LoaderExceptions)
                    {
                        Console.WriteLine($"LoaderException: {loaderEx.Message}");
                    }
                    continue; // Pula para o próximo assembly
                }

                var filteredTypes = from type in types
                                    where Attribute.IsDefined(type, attributeMapping)
                                    select type;

                foreach (var type in filteredTypes)
                {
                    fluentMappingsContainer.Add(type);
                }
            }
        }
    }
}
