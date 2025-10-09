using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class Atividade : EntidadeBase<int>
    {
        public virtual string Titulo { get; set; }
        public virtual string? Descricao { get; set; }
        public virtual string? CriteriosAceite { get; set; }
        public virtual Atividade? AtividadePai { get; set; }
        public virtual int? Pontuacao { get; set; }
        public virtual SituacaoAtividade? Situacao { get; set; }
        public virtual int? Ordem { get; set; }
        public virtual int ColunaId { get; set; }
        public virtual int ProjetoId { get; set; }
        public virtual int EmpresaId { get; set; }
        public virtual int UsuarioCriacaoId { get; set; }
        public virtual int? USuarioResponsavelId { get; set; }
        public virtual DateTime? DataPrazo { get; set; }
        public virtual DateTime DataCriacao { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual DateTime? DataDelecao { get; set; }
        public virtual int? UsuarioDelecaoId { get; set; }
        public virtual int Versao { get; set; }
    }
}
