using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Model.Authorization;
using OrgaSys.Server.Core.Model.Gerencia;
using System;
using System.Collections.Generic;

namespace OrgaSys.Server.Service.Services.Sistema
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
        IList<UsuarioProjetoGerenciaModel> GetUsuariosForGerencia(Usuario usuario, string? buscarPor, int empresaId, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataGerencia? tipoDataGerencia = null, bool isApenasGerenciados = false);
        UsuarioGerenciaModel GetUsuarioForGerenciaById(int usuarioId, int empresaId, DateTime? dataInicio, DateTime? dataFim, TipoDataGerencia? tipoDataGerencia, int? projetoId = null);
        IList<Usuario> GetUsuariosPorProjeto(int empresaId, int projetoId);
        IList<UsuarioProjetoGerencia> GetParticipantesProjetoGerencia(int empresaId, int projetoId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataGerencia? tipoDataGerencia = null);
    }
}
