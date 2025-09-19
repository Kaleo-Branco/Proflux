using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace OrgaSys.Server.Infra
{
    /// <summary>
    /// Métodos de extensão para facilitar o registro automático de serviços e repositórios no container de injeção de dependência.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registra automaticamente todas as classes que terminam com "Service" ou "Repository" e suas interfaces correspondentes
        /// (exemplo: EmailService e IEmailService) como serviços Scoped no container de DI.
        /// </summary>
        /// <param name="services">A coleção de serviços do ASP.NET Core.</param>
        /// <param name="assemblies">Assemblies onde buscar as classes para registro.</param>
        /// <returns>A própria coleção de serviços, permitindo encadeamento.</returns>
        public static IServiceCollection AddServicesAndRepositories(this IServiceCollection services, params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                // Busca todas as classes concretas que terminam com "Service"
                var serviceTypes = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"))
                    .ToList();

                foreach (var type in serviceTypes)
                {
                    // Procura a interface correspondente (ex: IEmailService para EmailService)
                    var interfaceType = type.GetInterfaces().FirstOrDefault(i => i.Name == $"I{type.Name}");
                    // Só registra se a interface existir e ainda não estiver registrada
                    if (interfaceType != null && !services.Any(s => s.ServiceType == interfaceType))
                    {
                        // Registra como Scoped (uma instância por request)
                        services.AddScoped(interfaceType, type);
                    }
                }

                // Busca todas as classes concretas que terminam com "Repository"
                var repositoryTypes = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Repository"))
                    .ToList();

                foreach (var type in repositoryTypes)
                {
                    // Procura a interface correspondente (ex: IEmailRepository para EmailRepository)
                    var interfaceType = type.GetInterfaces().FirstOrDefault(i => i.Name == $"I{type.Name}");
                    // Só registra se a interface existir e ainda não estiver registrada
                    if (interfaceType != null && !services.Any(s => s.ServiceType == interfaceType))
                    {
                        // Registra como Scoped (uma instância por request)
                        services.AddScoped(interfaceType, type);
                    }
                }
            }

            return services;
        }
    }
}