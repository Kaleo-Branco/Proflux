using OrgaySys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Model.Authorization;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IUsuarioService
    {
        LoginModel Login(string email, string password);
        Usuario GetById(int usuario);
        void CadastrarUsuario(int empresaId, string nome, string apelido, string documento, string funcao, string email, string telefone, string celular, string endereco, string cep, string numero, string cidade, string uf, string bairro, string observacao, string senha, bool isNovoUsuarioDoSistema = false);
    }
}
