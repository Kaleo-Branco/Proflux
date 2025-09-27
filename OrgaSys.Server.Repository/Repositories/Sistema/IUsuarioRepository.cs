using OrgaSys.Server.Repository.Repositories.Infra;
using OrgaSys.Server.Core.Entidade.Sistema;
using NHibernate.Criterion;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Usuario ValidaUsuarioEmailSenha(string email, string password);
        Usuario GetUsuarioByEmail(string email);
        IList<Usuario> ObterTodosPorGrupoId(int grupoId);
        DetachedCriteria VerificaUsuarioPermissao(Usuario usuario, int idEmpresa);
        IList<Usuario> GetAllUsuarios(int empresaId);
        IList<Usuario> ObterPorIds(IList<int> ids);
        String GetNomeUsuario(int usuarioId, int empresaId);
    }
}
