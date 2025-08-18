using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class PermissaoGrupo : EntidadeBase<int>
    {
        public virtual Empresa Empresa { get; set; }
        public virtual Permissao Permissao { get; set; }
        public virtual string Valor { get; set; }
        public virtual Grupo Grupo { get; set; }
    }
}
