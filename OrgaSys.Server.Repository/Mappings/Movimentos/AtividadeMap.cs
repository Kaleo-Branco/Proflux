using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class AtividadeMap : ClassMap<Atividade>
    {
        public AtividadeMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Titulo)
                .Length(100)
                .Not.Nullable();
            Map(x => x.Descricao)
                .CustomSqlType("VARCHAR(MAX)")
                .Nullable();
            References(x => x.AtividadePai)
                .Nullable()
                .LazyLoad();
            Map(x => x.Pontuacao)
                .Nullable();
            Map(x => x.Situacao)
                .CustomType<EnumStringType<SituacaoAtividade>>()
                .Nullable();
            Map(x => x.Ordem)
                .Nullable();
            References(x => x.Coluna)
                .Column("ColunaId")
                .Not.Nullable()
                .LazyLoad();
            References(x => x.Projeto)
                .Column("ProjetoId")
                .Not.Nullable()
                .LazyLoad();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.UsuarioCriacaoId)
                .Not.Nullable();
            Map(x => x.UsuarioResponsavel)
                .Nullable();
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            Map(x => x.DataPrazo)
                .Nullable();
            Map(x => x.UsuarioDelecaoId)
                .Nullable();
            Version(x => x.Versao);
            Where($"{nameof(Atividade.IsDeletado)} = 0");

        }
    }
}
