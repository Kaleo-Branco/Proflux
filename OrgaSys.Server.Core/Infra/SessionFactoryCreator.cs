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
    /// <summary>
    /// Responsável por criar e configurar instâncias de ISessionFactory do NHibernate,
    /// aplicando convenções, mappings e registrando no container central.
    /// Suporta cenários multi-tenant e multi-banco.
    /// </summary>
    public class SessionFactoryCreator
    {
        /// <summary>
        /// Cria e configura uma nova SessionFactory NHibernate, aplicando mappings e convenções
        /// de acordo com o tipo (default ou tenant), e registra no SessionFactoryContainer.
        /// </summary>
        /// <param name="sessionFactoringName">Nome identificador da session factory (ex: "default", "tenant").</param>
        /// <param name="connectionString">String de conexão com o banco de dados.</param>
        /// <returns>Instância configurada de ISessionFactory.</returns>
        public static ISessionFactory BuildSessionFactory(string sessionFactoringName, string connectionString)
        {
            try
            {
                if (string.IsNullOrEmpty(connectionString))
                    throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

                // Configura o Fluent NHibernate para usar SQL Server e o contexto de sessão customizado (por request)
                var sessionFactory = Fluently.Configure()
                    .Database(MsSqlConfiguration.MsSql2012.ConnectionString(connectionString))
                    .CurrentSessionContext<LazySessionContext>() // Garante que cada request tenha sua própria sessão
                    .Mappings(cfg =>
                    {
                        // Adiciona mappings de acordo com o tipo de session factory
                        if (sessionFactoringName.Equals("default"))       
                            AddMappingByAttribute(cfg.FluentMappings, typeof(DefaultMappingAttribute));                        
                        else                        
                            AddMappingByAttribute(cfg.FluentMappings, typeof(TenantMappingAttribute));                        

                        // Aplica convenções customizadas para foreign keys, referências e strings
                        cfg.FluentMappings
                            .Conventions.Add(typeof(CustomForeignKeyConvention))
                            .Conventions.Add(typeof(CustomReferenceConvention))
                            .Conventions.Add(typeof(CustomStringPropertyConvention));
                    })
                    .ExposeConfiguration(cfg =>
                    {
                        // Loga a configuração para depuração
                        Console.WriteLine("NHibernate Configuration:");
                        Console.WriteLine(cfg.Properties["connection.connection_string"]);

                        // Atualiza o schema do banco conforme os mappings (sem apagar dados)
                        new SchemaUpdate(cfg).Execute(false, true);
                    })
                    .BuildSessionFactory();

                // Registra a session factory criada no container global
                SessionFactoryContainer.Current.Add(sessionFactoringName, sessionFactory);

                return sessionFactory;
            }
            catch (FluentConfigurationException ex)
            {
                // Log detalhado em caso de erro de configuração do Fluent NHibernate
                Console.WriteLine("FluentConfigurationException: " + ex.Message);
                foreach (var reason in ex.PotentialReasons)
                {
                    Console.WriteLine("Potencial causa do erro: " + reason);
                }
                throw;
            }
            catch (Exception ex)
            {
                // Log genérico para outros erros
                Console.WriteLine("Um erro aconteceu ao tentar iniciar o SessionFactory: " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Adiciona ao FluentMappings todos os tipos marcados com o atributo de mapping informado (Default ou Tenant).
        /// Isso permite separar mappings por banco/tenant de forma automática.
        /// </summary>
        /// <param name="fluentMappingsContainer">Container de mappings do Fluent NHibernate.</param>
        /// <param name="attributeMapping">Atributo que identifica o tipo de mapping (DefaultMappingAttribute ou TenantMappingAttribute).</param>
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
                    // Adiciona ao mapping se o tipo possuir o atributo informado
                    if (Attribute.IsDefined(type, attributeMapping))
                    {
                        Console.WriteLine($"Mapping adicionado: {type.FullName}");
                        fluentMappingsContainer.Add(type);
                    }
                }
            }
        }
    }
}
