using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace OrgaSys.Server.Infra
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServicesAndRepositories(this IServiceCollection services, params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                // Registra classes que terminam com "Service"
                var serviceTypes = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"))
                    .ToList();

                foreach (var type in serviceTypes)
                {
                    var interfaceType = type.GetInterfaces().FirstOrDefault(i => i.Name == $"I{type.Name}");
                    if (interfaceType != null && !services.Any(s => s.ServiceType == interfaceType))
                    {
                        services.AddScoped(interfaceType, type);
                    }
                }

                // Registra classes que terminam com "Repository"
                var repositoryTypes = assembly.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Repository"))
                    .ToList();

                foreach (var type in repositoryTypes)
                {
                    var interfaceType = type.GetInterfaces().FirstOrDefault(i => i.Name == $"I{type.Name}");
                    if (interfaceType != null && !services.Any(s => s.ServiceType == interfaceType))
                    {
                        services.AddScoped(interfaceType, type);
                    }
                }
            }

            return services;
        }
    }
}