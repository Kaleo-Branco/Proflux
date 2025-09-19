using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class GrupoModel : EntidadeBase<int>
    {
        public string Nome { get; set; }
        public bool IsAtivo { get; set; }
        public bool IsGrupoSistema { get; set; }
        public bool IsGrupoAdministrador { get; set; }
        public string TipoGrupo { get; set; }
        public int? UsuarioResponsavelId { get; set; }
    }
}
