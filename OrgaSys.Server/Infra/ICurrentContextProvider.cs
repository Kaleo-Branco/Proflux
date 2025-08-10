using OrgaSys.Server.Core.Infra;
using System.Security.Claims;

public interface ICurrentContextProvider
{
    CurrentContext CurrentContext { get; }
}

public class CurrentContextProvider : ICurrentContextProvider
{
    public CurrentContext CurrentContext { get; }

    public CurrentContextProvider(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated == true)
        {
            CurrentContext = new CurrentContext
            {
                CurrentUsuarioId = int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0,
                CurrentUsuarioNome = user.FindFirst(ClaimTypes.Name)?.Value,
                CurrentUsuarioEmail = user.FindFirst(ClaimTypes.Email)?.Value,
                CurrentEmpresaId = int.TryParse(user.FindFirst("EmpresaId")?.Value, out var empreId) ? empreId : 0,
                CurrentTenantName = user.FindFirst("TenantName")?.Value
            };         
        }
        else
        {
            CurrentContext = new CurrentContext();
        }
    }
}