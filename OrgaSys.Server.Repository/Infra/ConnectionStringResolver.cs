using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Infra
{
    public interface IConnectionStringResolver
    {
        string GetConnectionString(string tenantKey = "default");
    }

    public class ConnectionStringResolver : IConnectionStringResolver
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAplicacaoService _aplicacaoService;

        public ConnectionStringResolver(IServiceProvider serviceProvider, IAplicacaoService aplicacaoService)
        {
            _serviceProvider = serviceProvider;
            _aplicacaoService = aplicacaoService;
        }

        public string GetConnectionString(string tenantKey = "default")
        {
            if (tenantKey == "default")
            {
                return _aplicacaoService.ConnectionStringDefault;
            }

            // Tentar obter do contexto HTTP primeiro
            var httpContextAccessor = _serviceProvider.GetService<IHttpContextAccessor>();
            if (httpContextAccessor?.HttpContext != null)
            {
                var currentContext = httpContextAccessor.HttpContext.RequestServices.GetService<ICurrentContext>();
                if (currentContext?.IsAutenticado == true && !string.IsNullOrEmpty(currentContext.ConnectionStringOrganizacao))
                {
                    return currentContext.ConnectionStringOrganizacao;
                }
            }

            // Fallback para criar escopo manual
            using var scope = _serviceProvider.CreateScope();
            var scopedContext = scope.ServiceProvider.GetService<ICurrentContext>();
            
            if (scopedContext?.IsAutenticado == true && !string.IsNullOrEmpty(scopedContext.ConnectionStringOrganizacao))
            {
                return scopedContext.ConnectionStringOrganizacao;
            }

            return _aplicacaoService.ConnectionStringDefault;
        }
    }
}