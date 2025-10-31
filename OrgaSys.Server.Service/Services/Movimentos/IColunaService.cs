using OrgaSys.Server.Core.Entidade.Movimentos;
using System.Collections.Generic;
using static OrgaSys.Server.Core.Domain.ValueObject.PermissionKey.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IColunaService
    {
        void Salvar(int empresaId, int usuarioId, Coluna coluna);
        IList<Coluna> ObterPorProjeto(int projetoId);
        int ObterTotalDeColunas(int projetoId);
        void SalvarColunaReordenada(int empresaId, int usuarioId, int projetoId, int ordem, string nome, bool isPermiteAFazer, bool isPermiteEmProgresso, bool isPermiteConcluido, bool isPermiteBloqueado);
        void ExcluirColunaReordenada(int usuarioId, Coluna coluna);
    }
}
