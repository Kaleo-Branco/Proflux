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
                .Not.Nullable()
                .LazyLoad();
            References(x => x.Projeto)
                .Not.Nullable()
                .LazyLoad();
            References(x => x.Empresa)
                .Not.Nullable()
                .LazyLoad();
            References(x => x.UsuarioCriacao)
                .Not.Nullable()
                .LazyLoad();
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            References(x => x.UsuarioDelecao)
                .Nullable()
                .LazyLoad();
            Version(x => x.Versao);
            Where($"{nameof(Atividade.IsDeletado)} = 0");

        }
    }
}
