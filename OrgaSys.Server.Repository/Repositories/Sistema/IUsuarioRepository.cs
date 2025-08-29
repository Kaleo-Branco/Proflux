using OrgaSys.Server.Repository.Repositories.Infra;
using OrgaSys.Server.Core.Entidade.Sistema;
using NHibernate.Criterion;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Usuario ValidaUsuarioEmailSenha(string email, string password);
        void Salvar(Usuario usuario);
        Usuario GetUsuarioByEmail(string email);
        Usuario GetById(int id, bool isProxy = true); 
        IList<Usuario> ObterTodosPorGrupoId(int grupoId);
        DetachedCriteria VerificaUsuarioPermissao(Usuario usuario, int idEmpresa);
        IList<Usuario> GetAllUsuarios(int empresaId);
    }
}
