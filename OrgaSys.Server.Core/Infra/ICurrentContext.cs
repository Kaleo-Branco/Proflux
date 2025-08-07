using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra
{
    public interface ICurrentContext
    {
        int? CurrentUsuarioId { get; set; }
        string NomeUsuario { get; set; }
        int? CurrentEmpresaId { get; set; }
        string ConnectionStringOrganizacao { get; set; }
        string Email { get; set; }
        bool IsAutenticado { get; set; }
    }
}
