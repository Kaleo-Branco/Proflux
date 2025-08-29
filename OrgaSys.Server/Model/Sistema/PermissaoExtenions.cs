using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Model.Sistema
{
    public static class PermissaoExtenions
    {
        public static IEnumerable<PermissaoModel> ToPermissaoModel(this IEnumerable<Permissao> permissoes, IEnumerable<PermissaoSelectModel> permissoesSelecionadas)
        {
            if (permissoes == null || !permissoes.Any())
                return null;

            return permissoes.Where(x => x.PaiPermissao == null).Select(permissao => new PermissaoModel(permissao, permissoes, permissoesSelecionadas));
        }
    }
}
