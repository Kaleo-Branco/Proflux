using NHibernate.Criterion;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IPermissaoRepository
    {
        Permissao ObterPorId(int id, bool isProxy = true);
        IList<Permissao> BuscaPermissaoMenu(DetachedCriteria permissaoGrupoSubquery, int idEmpresa);
        IList<Permissao> BuscaPermissaoDistinctPorUsuario(int usuarioId, int empresaId, bool isAdmin);
        IEnumerable<Permissao> GetAllPermissoes();
        IList<PermissaoGrupo> GetPermissoesByGrupoId(int grupoId, int empresaId);
        IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId);
        IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId);
    }
}
