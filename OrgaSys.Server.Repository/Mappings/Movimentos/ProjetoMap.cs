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
            Map(x => x.DataConclusao)
                .Nullable();
            Map(x => x.DataInicio)
                .Nullable();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.UsuarioCriacaoId)
                .Not.Nullable();
            Map(x => x.IsDeletado)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            Map(x => x.UsuarioDelecaoId)
                .Nullable();
            HasMany(x => x.Gerentes)
                .KeyColumn("ProjetoId")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdProjetoGerente");
            HasMany(x => x.Colunas)
                .KeyColumn("ProjetoId")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdProjeto")
                .Where($"{nameof(Coluna.IsDeletado)} = 0")
                .OrderBy("Ordem ASC");
            HasMany(x => x.Atividades)
                .KeyColumn("ProjetoId")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdProjetoAtividade")
                .Where($"{nameof(Atividade.IsDeletado)} = 0");
            HasMany(x => x.Participantes)
                .KeyColumn("ProjetoId")
                .Cascade.AllDeleteOrphan()
                .ExtraLazyLoad()
                .Inverse()
                .ForeignKeyConstraintName("FK_IdParticipanteProjeto");
            Version(x => x.Versao);
            Where($"{nameof(Projeto.IsDeletado)} = 0");
        }
    }
}
