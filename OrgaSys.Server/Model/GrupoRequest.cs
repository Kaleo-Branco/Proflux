using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Model
{
    public class GrupoRequest : EntidadeBase<int>
    {
        public string Nome { get; set; }
        public int? UsuarioResponsavelId { get; set; }
    }
}
