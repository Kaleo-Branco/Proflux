using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class ParticipanteProjeto : EntidadeBase<int>
    {
        public virtual int EmpresaId { get; set; }
        public virtual TipoEntidade TipoEntidade { get; set; }
        public virtual int EntidadeId { get; set; }
        public virtual Projeto Projeto { get; set; }
        public virtual int Versao { get; set; }
    }
}
