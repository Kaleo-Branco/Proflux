using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Infra;
public class CurrentContext : ICurrentContext
{
    public int? CurrentUsuarioId { get; set; }
    public string NomeUsuario { get; set; }
    public int? CurrentEmpresaId { get; set; }
    public string ConnectionStringOrganizacao { get; set; }
    public string Email { get; set; }
    public bool IsAutenticado { get; set; }
}

