namespace OrgaSys.Server.Model.Movimentos.Projeto
{
    public class ColunaUpdateRequest
    {
        public string Nome { get; set; }
        public bool IsConcluirAtividade { get; set; }
        public virtual bool IsPermiteAFazer { get; set; }
        public virtual bool IsPermiteEmProgresso { get; set; }
        public virtual bool IsPermiteConcluido { get; set; }
        public virtual bool IsPermiteBloqueado { get; set; }
    }
}
