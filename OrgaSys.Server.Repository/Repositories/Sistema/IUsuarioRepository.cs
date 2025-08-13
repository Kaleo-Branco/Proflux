using OrgaSys.Server.Repository.Repositories.Infra;
using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Usuario ValidaUsuarioEmailSenha(string email, string password);
        void Salvar(Usuario usuario);
        Usuario GetUsuarioByEmail(string email);
    }
}
