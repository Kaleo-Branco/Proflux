using OrgaySys.Server.Core.Entidade.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaySys.Server.Core.Entidade.Sistema
{
    public class Organizacao : EntidadeBase<int>
    {
        public virtual string RazaoSocial { get; set; }
        public virtual string NomeFantasia { get; set; }
        public virtual string CPF_CNPJ { get; set; }
        public virtual string TenantName { get; set; }
    }
}
