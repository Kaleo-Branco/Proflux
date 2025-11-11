using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ColunaModel : EntidadeBase<int>
    {
        public string Nome { get; set; }
        public int Ordem { get; set; }
        public int ProjetoId { get; set; }
        public bool IsConcluirAtividade { get; set; }
        public bool IsPermiteAFazer { get; set; }
        public bool IsPermiteEmProgresso { get; set; }
        public bool IsPermiteConcluido { get; set; }
        public bool IsPermiteBloqueado { get; set; }
        public SituacaoAtividade? AtividadeStatus { get; set; }
    }
}
