using OrgaySys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class Projeto : EntidadeBase<int>
    {
        public virtual int Id { get; set; }
        public virtual string Nome { get; set; }
    }
}
