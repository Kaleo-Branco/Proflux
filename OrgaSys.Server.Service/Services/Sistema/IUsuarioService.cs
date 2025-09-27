using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Authorization;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IUsuarioService
    {
        LoginModel Login(string email, string password);
        Usuario GetById(int usuario);
        void CadastrarUsuario(int empresaId, string nome, string apelido, string documento, string funcao, string email, string telefone, string celular, string endereco, string cep, string numero, string cidade, string uf, string bairro, string observacao, string senha, bool isNovoUsuarioDoSistema = false);
        IList<Usuario> ObterTodosPorGrupoId(int grupoId);
        IList<Usuario> GetAllUsuarios(int empresaId);
        IList<Usuario> ObterPorIds(IList<int> ids);
        String GetNomeUsuario(int usuarioId, int empresaId);

    }
}
