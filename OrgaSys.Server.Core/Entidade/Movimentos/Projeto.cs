using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class Projeto : EntidadeBase<int>
    {
        public virtual int Id { get; set; }
        public virtual string Titulo {get; set; }
        public virtual string? Descricao { get; set; }
        public virtual SituacaoProjeto Situacao { get; set; }
        public virtual DateTime DataCriacao { get; set; }
        public virtual DateTime? DataConclusao { get; set; }
        public virtual DateTime? DataInicio { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual TipoEntidade? EntidadeGerente { get; set; }
        public virtual int? Gerente { get; set; }
        public virtual Usuario UsuarioCriacao { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual DateTime? DataDelecao { get; set; }
        public virtual Usuario? UsuarioDelecao { get; set; }
        public virtual int Versao { get; set; }
        public virtual IList<Coluna>? Colunas { get; set; }
        public virtual IList<Atividade>? Atividades { get; set; }
        public virtual int? SomaPontuacao { get { return Atividades?.Where(a => a.Pontuacao.HasValue).Sum(a => a.Pontuacao.Value) ?? 0; }}
    }
}
