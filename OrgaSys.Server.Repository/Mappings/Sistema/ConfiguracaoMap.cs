using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [TenantMapping]
    public class ConfiguracaoMap : ClassMap<Configuracao>
    {
        public ConfiguracaoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Descricao)
                .Length(250)
                .Not.Nullable();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.TipoCampo)
                .Length(50)
                .Not.Nullable()
                .CustomType<EnumStringType<TipoCampoConfiguracao>>();
            Map(x => x.Chave)
                .Length(100)
                .Not.Nullable();
            Map(x => x.Valor)
                .Not.Nullable();
            Map(x => x.TipoConfig)
                .Length(50)
                .Not.Nullable()
                .CustomType<EnumStringType<TipoConfig>>();
        }
    }
}
