using OrgaySys.Server.Core.Entidade.Utility;

namespace OrgaySys.Server.Core.Entidade.Sistema
{
    public class Usuario : EntidadeBase<int>
    {
        public virtual string Email { get; set; }
        public virtual string Password { get; set; }
        public virtual int OrganizacaoId { get; set; }
    }
}
