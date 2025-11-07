using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Model.Movimentos.Projeto;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IProjetoService
    {
        void Salvar(int empresaId, int usuarioId, Projeto projeto);
        void Salvar(Projeto projeto, ProjetoUpdateModel model);
        Projeto ObterPorId(int empresaId, int projetoId);
        IList<Projeto> ObterTodos(int empresaId, Usuario usuario, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null);
        IList<Projeto> ObterProjetosDoUsuario(Usuario usuario, string? nomeProjeto, DateTime? dataInicio, DateTime? dataFinal);
        IList<Projeto> GetProjetosForGerencia(Usuario usuario, int empresaId, string? buscarPor, DateTime? dataInicio = null, DateTime? dataFim = null, TipoDataProjeto? tipoDataProjeto = null, SituacaoProjeto? situacaoProjeto = null);
        void Excluir(Projeto projeto, int usuarioId);
    }
}