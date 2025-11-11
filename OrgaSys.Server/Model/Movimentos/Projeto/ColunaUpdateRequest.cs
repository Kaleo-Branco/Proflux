using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Model.Movimentos.Projeto
{
    public class ColunaUpdateRequest
    {
        public string Nome { get; set; }
        public bool IsConcluirAtividade { get; set; }
        public bool IsPermiteAFazer { get; set; }
        public bool IsPermiteEmProgresso { get; set; }
        public bool IsPermiteConcluido { get; set; }
        public bool IsPermiteBloqueado { get; set; }
        public SituacaoAtividade? AtividadeStatus { get; set; }
    }
}
