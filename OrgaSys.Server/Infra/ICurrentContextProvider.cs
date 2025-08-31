using OrgaSys.Server.Core.Infra;
using System.Security.Claims;

/// <summary>
/// Interface que define um provedor para obter o contexto atual do usuário autenticado.
/// </summary>
public interface ICurrentContextProvider
{
    /// <summary>
    /// Obtém o contexto atual do usuário, contendo informações como ID, nome, e-mail, empresa e tenant.
    /// </summary>
    CurrentContext CurrentContext { get; }
}

/// <summary>
/// Implementação de ICurrentContextProvider que extrai informações do usuário autenticado
/// a partir do contexto HTTP atual (ClaimsPrincipal).
/// </summary>
public class CurrentContextProvider : ICurrentContextProvider
{
    /// <summary>
    /// Instância do contexto atual preenchida com os dados do usuário autenticado.
    /// </summary>
    public CurrentContext CurrentContext { get; }

    /// <summary>
    /// Construtor que inicializa o contexto atual com base nos claims do usuário autenticado.
    /// Caso o usuário não esteja autenticado, inicializa um contexto vazio.
    /// </summary>
    /// <param name="httpContextAccessor">Acessor para o contexto HTTP atual.</param>
    public CurrentContextProvider(IHttpContextAccessor httpContextAccessor)
    {
        // Obtém o usuário autenticado do contexto HTTP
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