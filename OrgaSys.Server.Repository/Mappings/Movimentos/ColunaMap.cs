using FluentNHibernate.Mapping;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class ColunaMap : ClassMap<Coluna>
    {
        public ColunaMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Nome)
                .Length(50)
                .Not.Nullable();
            Map(x => x.Ordem)
                .Not.Nullable();
            References(x => x.Projeto)
                .Not.Nullable()
                .LazyLoad();
            References(x => x.Empresa)
                .Not.Nullable()
                .LazyLoad();
            References(x => x.UsuarioCriacao)
                .Not.Nullable()
                .LazyLoad();
            HasMany(x => x.Atividades)
                .KeyColumn("Coluna")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdColuna");
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            References(x => x.UsuarioDelecao)
                .Nullable()
                .LazyLoad();
            Version(x => x.Versao);
            Where($"{nameof(Coluna.IsDeletado)} = 0");
        }
    }
}
