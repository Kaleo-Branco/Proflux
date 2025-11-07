using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class Atividade : EntidadeBase<int>
    {
        public virtual string Titulo { get; set; }
        public virtual string? Descricao { get; set; }
        public virtual string? CriteriosAvaliacao { get; set; }
        public virtual Atividade? AtividadePai { get; set; }
        public virtual int? Pontuacao { get; set; }
        private SituacaoAtividade? _situacao;
        public virtual SituacaoAtividade? Situacao
        {
            get => _situacao;
            set
            {
                _situacao = value;
                if (_situacao == SituacaoAtividade.Concluido)
                {
                    DataConclusao = DateTime.Now;
                }
                else
                {
                    DataConclusao = null;
                }
            }
        }
        public virtual PriotidadeTarefa Prioridade { get; set; }
        public virtual int? Ordem { get; set; }
        public virtual int ColunaId { get; set; }
        public virtual int ProjetoId { get; set; }
        public virtual int EmpresaId { get; set; }
        public virtual int UsuarioCriacaoId { get; set; }
        public virtual int? UsuarioResponsavelId { get; set; }
        public virtual DateTime? DataPrazo { get; set; }
        public virtual DateTime DataCriacao { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual DateTime? DataDelecao { get; set; }
        public virtual DateTime? DataConclusao { get; set; }
        public virtual int? UsuarioDelecaoId { get; set; }
        public virtual int Versao { get; set; }
    }
}