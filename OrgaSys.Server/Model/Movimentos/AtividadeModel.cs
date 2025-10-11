namespace OrgaSys.Server.Model.Movimentos
{
    public class AtividadeModel
    {
        public virtual int Id { get; set; }
        public virtual string Titulo { get; set; }
        public virtual DateTime? DataPrazo { get; set; }
        public virtual string Situacao { get; set; }
        public virtual string SituacaoDescription { get; set; }
        public virtual int? Pontuacao { get; set; }
        public virtual int ProjetoId { get; set; }
    }
}
