using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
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
                .Column("ProjetoId")
                .Not.Nullable()
                .LazyLoad();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.UsuarioCriacaoId)
                .Not.Nullable();
            HasMany(x => x.Atividades)
                .KeyColumn("ColunaId")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdColuna");
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            Map(x => x.UsuarioDelecaoId)
                .Nullable();
            Map(x => x.IsDeletado)
                .Not.Nullable()
                .Default("0");
            Map(x => x.IsPermiteAFazer)
                .Not.Nullable()
                .Default("0");
            Map(x => x.IsPermiteEmProgresso)
               .Not.Nullable()
               .Default("0");
            Map(x => x.IsPermiteConcluido)
               .Not.Nullable()
               .Default("0");
            Map(x => x.IsPermiteBloqueado)
               .Not.Nullable()
               .Default("0");
            Map(x => x.AtividadeStatus)
                .Length(50)
                .Nullable()
                .CustomType<EnumStringType<SituacaoAtividade>>();
            Version(x => x.Versao);
            Where($"{nameof(Coluna.IsDeletado)} = 0");
        }
    }
}
