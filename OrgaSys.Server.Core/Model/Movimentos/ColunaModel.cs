using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ColunaModel : EntidadeBase<int>
    {
        public string Nome { get; set; }
        public int Ordem { get; set; }
        public int ProjetoId { get; set; }
        public bool IsConcluirAtividade { get; set; }
        public virtual bool IsPermiteAFazer { get; set; }
        public virtual bool IsPermiteEmProgresso { get; set; }
        public virtual bool IsPermiteConcluido { get; set; }
        public virtual bool IsPermiteBloqueado { get; set; }
    }
}
