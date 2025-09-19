using NHibernate.Criterion;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IPermissaoRepository : IRepository<Permissao>
    {
        IList<Permissao> BuscaPermissaoMenu(DetachedCriteria permissaoGrupoSubquery, int idEmpresa);
        IList<Permissao> BuscaPermissaoDistinctPorUsuario(int usuarioId, int empresaId, bool isAdmin);
        IEnumerable<Permissao> GetAllPermissoes();
        IEnumerable<PermissaoSelectModel> ObterPermissoesPorGrupo(int empresaId, int grupoId);
        IEnumerable<Permissao> ObterTodasPermissoesPorEmpresa(int empresaId);
    }
}
