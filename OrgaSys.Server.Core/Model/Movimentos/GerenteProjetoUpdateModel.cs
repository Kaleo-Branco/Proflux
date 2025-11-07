using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class GerenteProjetoUpdateModel
    {
        public int Id { get; set; }
        public int EntidadeId { get; set; }
        public string EntidadeGerente { get; set; }
        public int ProjetoId { get; set; }
        public int EmpresaId { get; set; }
    }
}
