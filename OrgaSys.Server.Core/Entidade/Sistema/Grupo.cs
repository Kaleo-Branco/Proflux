using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class Grupo : EntidadeBase<int>
    {
        public virtual string Nome { get; set; }
        public virtual bool IsAtivo { get; set; }
        public virtual bool IsDeletado { get; set; }
        public virtual DateTime? DataDelecao { get; set; }
        public virtual IList<PermissaoGrupo> Permissoes { get; set; }
        public virtual Empresa Empresa { get; set; }
        public virtual bool IsGrupoSistema { get; set; }
        public virtual bool IsGrupoAdministrador
        {
            get { return Nome == KeySistema.KeyUtils.GrupoAdministrador && IsGrupoSistema; }
        }
        public virtual TipoUsuario TipoGrupo { get; set; }
        public virtual int? UsuarioResponsavelId { get; set; }
    }
}
