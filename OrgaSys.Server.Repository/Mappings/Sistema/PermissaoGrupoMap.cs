using FluentNHibernate.Mapping;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [DefaultMapping]
    public class PermissaoGrupoMap : ClassMap<PermissaoGrupo>
    {
        public PermissaoGrupoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            References(x => x.Empresa)
                .LazyLoad()
                .Not.Nullable();
            References(x => x.Grupo)
                .LazyLoad()
                .Not.Nullable();
            References(x => x.Permissao)
                .LazyLoad()
                .Not.Nullable();
            Map(x => x.Valor)
                .Nullable();
        }
    }
}
