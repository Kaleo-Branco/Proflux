using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IPermissaoService
    {
        IList<Permissao> ObterMenuNavegacao(Usuario usuario, int idEmpresa);
        IList<Permissao> BuscaPermissaoDistinctPorUsuario(Usuario usuario, int idEmpresa);
    }
}
