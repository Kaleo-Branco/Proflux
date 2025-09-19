namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class AtividadeRequestModel
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public int? AtividadePaiId { get; set; }
        public int? Pontuacao { get; set; }
        public string Situacao { get; set; }
        public int? Ordem { get; set; }
        public int? ColunaId { get; set; }
        public int ProjetoId { get; set; }
    }
}
