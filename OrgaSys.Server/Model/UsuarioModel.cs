using OrgaSys.Server.Core.Entidade.Utility;
using OrgaSys.Server.Core.Model.Sistema;

namespace OrgaSys.Server.Model
{
    public class UsuarioModel : EntidadeBase<int>
    {
        public string Empresa { get; set; }
        public int EmpresaId { get; set; }
        public string Nome { get; set; }
        public string Sobrenome { get; set; }
        public string Email { get; set; }
        public string Celular { get; set; }
        public string Funcao { get; set; }
        public string Status { get; set; }
        public string StatusDescription { get; set; }
        public IList<GrupoModel> Grupos { get; set; }
    }
}
