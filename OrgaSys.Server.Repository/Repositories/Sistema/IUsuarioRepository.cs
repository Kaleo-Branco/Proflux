using MimeKit.Encodings;
using NHibernate.Criterion;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Usuario GetUsuarioByEmail(string email);
        IList<Usuario> ObterTodosPorGrupoId(int grupoId, string? buscarPor = null);
        DetachedCriteria VerificaUsuarioPermissao(Usuario usuario, int idEmpresa);
        IList<Usuario> GetAllUsuarios(string? buscarPor, StatusUsuario? status, int empresaId);
        IList<Usuario> ObterPorIds(IList<int> ids);
        String GetNomeUsuario(int usuarioId, int empresaId);
        Usuario GetUsuarioByEmailAndEmpresaId(string email, int empresaId);
    }
}
