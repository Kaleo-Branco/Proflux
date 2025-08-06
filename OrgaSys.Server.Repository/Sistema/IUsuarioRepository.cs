using OrgaySys.Server.Core.Entidade.Sistema;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Sistema
{
    public interface IUsuarioRepository
    {
        Usuario ValidaUsuarioEmailSenha(string email, string password);
    }
}
