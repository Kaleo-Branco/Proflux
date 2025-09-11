using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class GerenteProjeto : EntidadeBase<int>
    {
        public virtual int EmpresaId { get; set; }
        public virtual TipoEntidade EntidadeGerente { get; set; }
        public virtual int EntidadeId { get; set; }
        public virtual Projeto Projeto { get; set; }
        public virtual int Versao { get; set; }
    }
}
