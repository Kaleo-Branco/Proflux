using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class Permissao : EntidadeBase<int>
    {
        public virtual string Codigo { get; set; }
        public virtual Permissao PaiPermissao { get; set; }
        public virtual string Descricao { get; set; }
        public virtual string ViewUrl { get; set; }
        public virtual string Icone { get; set; }
        public virtual TipoPermissao TipoPermissao { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual IList<Permissao> FilhosPermissao { get; set; }
        public virtual bool IsApenasAdmin { get; set; }
        public virtual int Ordem { get; set; }
        public Permissao()
        {
            FilhosPermissao = new List<Permissao>();
        }
    }
}
