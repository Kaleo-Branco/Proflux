using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [DefaultMapping]
    public class PermissaoMap : ClassMap<Permissao>
    {
        public PermissaoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Codigo)
                .Length(50)
                .Not.Nullable()
                .Index("IX_Permissao_Codigo")
                .Unique();
            References(x => x.PaiPermissao).Column("PermissaoId");
            Map(x => x.Descricao)
                .Length(200)
                .Not.Nullable();
            Map(x => x.ViewUrl)
                .Length(200)
                .Nullable();
            Map(x => x.Icone)
                .Length(200)
                .Nullable();
            Map(x => x.TipoPermissao)
                .CustomType<EnumStringType<TipoPermissao>>();
            References(x => x.Empresa)
                .LazyLoad()
                .Nullable();
            Map(x => x.IsApenasAdmin)
                .Default("0");
            Map(x => x.Ordem)
                .Default("0");
            HasMany(x => x.FilhosPermissao)
                .KeyColumn("PermissaoId")
                .Cascade.All()
                .ExtraLazyLoad()
                .ForeignKeyConstraintName("FK_Permissao_Permissao");
        }
    }
}
