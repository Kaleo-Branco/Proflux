using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IPermissaoGrupoRepository
    {
        void Salvar(IEnumerable<PermissaoGrupo> permissaoGrupos);
        void Salvar(PermissaoGrupo permissaoGrupos);
        void Excluir(IEnumerable<PermissaoGrupo> permissaoGrupos);
        void AdicionarPermissoes(IList<PermissaoGrupo> permissoesGrupo, Dictionary<int, string> permissoesAdding, Empresa empresa, int grupoId);
    }
}
