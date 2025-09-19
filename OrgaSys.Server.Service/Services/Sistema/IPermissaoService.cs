using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IPermissaoService
    {
        IList<Permissao> ObterMenuNavegacao(Usuario usuario, int idEmpresa);
        IList<Permissao> BuscaPermissaoDistinctPorUsuario(Usuario usuario, int idEmpresa);
        void SalvarPermissoes(int idEmpresa, int grupoId, Dictionary<int, string> permissoesAdding);
        void AtribuiPermissoesAoGrupo(Grupo grupo, Empresa empresa);
        IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId);
        IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId);
    }
}
