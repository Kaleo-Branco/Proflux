using OrgaSys.Server.Core.Entidade.Sistema;

namespace OrgaSys.Server.Core.Infra
{
    public class CurrentContext
    {
        public int CurrentUsuarioId { get; set; }
        public string CurrentUsuarioNome { get; set; }
        public string CurrentUsuarioEmail { get; set; }
        public int CurrentEmpresaId { get; set; }
        public string CurrentTenantName { get; set; }
    }
}

