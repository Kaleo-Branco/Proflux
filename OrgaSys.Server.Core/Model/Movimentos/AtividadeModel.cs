using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class AtividadeModel : EntidadeBase<int>
    {
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string? CriteriosAvaliacao { get; set; }
        public int? Pontuacao { get; set; }
        public string Situacao { get; set; }
        public string SituacaoDescription { get; set; }
        public string Prioridade { get; set; }
        public string PrioridadeDescription { get; set; }
        public int Ordem { get; set; }
        public int ColunaId { get; set; }
        public int ProjetoId { get; set; }
        public int EmpresaId { get; set; }
        public int UsuarioCriacaoId { get; set; }
        public int? UsuarioResponsavelId { get; set; }
        public DateTime? DataPrazo { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool IsDeletado { get; set; }
        public DateTime? DataDelecao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int? UsuarioDelecaoId { get; set; }
        public string? UsuarioResponsavelNome { get; set; }
    }
}
