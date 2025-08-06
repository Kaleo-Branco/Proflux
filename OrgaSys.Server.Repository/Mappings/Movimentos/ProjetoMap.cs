using FluentNHibernate.Mapping;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaySys.Server.Core.Entidade.Sistema;
using OrgaySys.Server.Core.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class ProjetoMap : ClassMap<Projeto>
    {
        public ProjetoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Nome)
                .Length(200)
                .Not.Nullable();
        }
    }
}
