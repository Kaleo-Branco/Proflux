using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class ProjetoMap : ClassMap<Projeto>
    {
        public ProjetoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Titulo)
                .Length(100)
                .Not.Nullable();
            Map(x => x.Descricao)
                .CustomSqlType("VARCHAR(MAX)")
                .Nullable();
            Map(x => x.Situacao)
                .CustomType<EnumStringType<SituacaoProjeto>>()
                .Not.Nullable();
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.EntidadeGerente)
                .CustomType<EnumStringType<TipoEntidade>>()
                .Nullable();
            Map(x => x.Gerente)
                .Nullable();
            Map(x => x.DataConclusao)
                .Nullable();
            Map(x => x.DataInicio)
                .Nullable();
            References(x => x.Empresa)
                .Not.Nullable()
                .LazyLoad();
            References(x => x.UsuarioCriacao)
                .Not.Nullable()
                .LazyLoad();
            Map(x => x.IsDeletado)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            References(x => x.UsuarioDelecao)
                .Nullable()
                .LazyLoad();
            HasMany(x => x.Colunas)
                .KeyColumn("Projeto")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdProjeto");
            HasMany(x => x.Atividades)
                .KeyColumn("Projeto")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdProjetoAtividade");
            Version(x => x.Versao);
            Where($"{nameof(Projeto.IsDeletado)} = 0");
        }
    }
}
