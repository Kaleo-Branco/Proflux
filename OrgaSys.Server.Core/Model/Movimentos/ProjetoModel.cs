using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ProjetoModel : EntidadeBase<int>
    {
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string Situacao { get; set; }
        public string SituacaoDescricao { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime? DataInicio { get; set; }
        public int EmpresaId { get; set; }
        public IList<ColunaModel>? Colunas { get; set; }
        public IList<AtividadeModel>? Atividades { get; set; }
        public IList<ParticipanteProjetoModel>? ParticipanteProjeto { get; set; }
        public IList<GerenteProjetoModel>? GerenteProjeto { get; set; }
        public int? SomaPontuacao { get; set; }
        public decimal? PorcentagemConcluido { get; set; }
    }
}
