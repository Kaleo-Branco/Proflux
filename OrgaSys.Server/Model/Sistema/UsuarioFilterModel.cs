using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Model.Sistema
{
    public class UsuarioFilterModel
    {
        public string? BuscarPor { get; set; }
        public string? Funcao { get; set; }
        public StatusUsuario? Status { get; set; }
    }
}
