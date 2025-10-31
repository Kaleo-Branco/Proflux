namespace OrgaSys.Server.Model.Movimentos.Projeto
{
    public class ColunaCreateRequest
    {
        public string Nome { get; set; }
        public int? Ordem { get; set; }
        public virtual bool IsPermiteAFazer { get; set; }
        public virtual bool IsPermiteEmProgresso { get; set; }
        public virtual bool IsPermiteConcluido { get; set; }
        public virtual bool IsPermiteBloqueado { get; set; }
    }
}
