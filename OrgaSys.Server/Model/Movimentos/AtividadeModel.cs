namespace OrgaSys.Server.Model.Movimentos
{
    public class AtividadeModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime? DataPrazo { get; set; }
        public DateTime? DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public string Situacao { get; set; }
        public string SituacaoDescription { get; set; }
        public int? Pontuacao { get; set; }
        public int ProjetoId { get; set; }
    }
}
