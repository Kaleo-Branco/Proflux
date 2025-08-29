using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class Coluna : EntidadeBase<int>
    {
        public virtual int Id { get; set; }
        public virtual string Nome { get; set; }
        public virtual int Ordem { get; set; }
        public virtual Projeto Projeto { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual Usuario UsuarioCriacao { get; set; }
        public virtual IList<Atividade>? Atividades { get; set; }
        public virtual DateTime DataCriacao { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual DateTime? DataDelecao { get; set; }
        public virtual Usuario? UsuarioDelecao { get; set; }
        public virtual int Versao { get; set; }
    }
}
