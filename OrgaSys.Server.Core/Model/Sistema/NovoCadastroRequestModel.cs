using OrgaSys.Server.Core.Entidade.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Sistema
{
    public class NovoCadastroRequestModel
    {
        public EmpresaRequestModel? Empresa { get; set; }
        public UsuarioRequestModel Usuario { get; set; }
    }
}
