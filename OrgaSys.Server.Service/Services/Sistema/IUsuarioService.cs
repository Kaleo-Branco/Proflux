using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Authorization;
using OrgaSys.Server.Core.Model.Gerencia;

namespace OrgaSys.Server.Service.Sistema
{
    public interface IUsuarioService
    {
        LoginModel Login(string email, string password);
        Usuario GetById(int usuario);
        void CadastrarUsuario(int empresaId, string nome, string apelido, string documento, string funcao, string email, string telefone, string celular, string endereco, string cep, string numero, string cidade, string uf, string bairro, string observacao, DateTime? dataAniversario, IList<int> gruposIds);
        IList<Usuario> ObterTodosPorGrupoId(int grupoId, string? buscarPor = null);
        IList<Usuario> GetAllUsuarios(string? buscarPor, StatusUsuario? status, int empresaId);
        IList<Usuario> ObterPorIds(IList<int> ids);
        void Salvar(Usuario usuario);
        void Deletar(Usuario usuario);
        void AtivarInativar(Usuario usuario);
        bool IsUsuarioGerenteGrupo(int usuarioId, int empresaId);
        IList<UsuarioGerenciaModel> GetUsuariosForGerencia(Usuario usuario, string? buscarPor, int empresaId, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataGerencia? tipoDataGerencia = null, bool isApenasGerenciados = false);
        IList<Usuario> GetUsuariosPorProjeto(int empresaId, int projetoId);
        IList<UsuarioProjetoGerencia> GetParticipantesProjetoGerencia(int empresaId, int projetoId);
    }
}
