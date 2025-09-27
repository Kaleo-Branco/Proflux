using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IProjetoService
    {
        void Salvar(int empresaId, int usuarioId, Projeto projeto);
        Projeto ObterPorId(int empresaId, int projetoId);
        IList<Projeto> ObterTodos(int empresaId, string? nomeProjeto, SituacaoProjeto situacaoProjeto, DateTime? dataInicio = null, DateTime? dataFinal = null);
    }
}