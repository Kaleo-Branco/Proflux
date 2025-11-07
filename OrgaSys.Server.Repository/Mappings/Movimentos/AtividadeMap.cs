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
            Map(x => x.Prioridade)
                .CustomType<EnumStringType<PriotidadeTarefa>>()
                .Nullable();
            Map(x => x.Ordem)
                .Nullable();
            Map(x => x.ColunaId)
                .Not.Nullable();
            Map(x => x.ProjetoId)
                .Not.Nullable();
            Map(x => x.CriteriosAvaliacao)
                .CustomSqlType("VARCHAR(MAX)")
                .Nullable();
            Map(x => x.DataPrazo)
                .Nullable();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.UsuarioCriacaoId)
                .Not.Nullable();
            Map(x => x.UsuarioResponsavelId)
                .Nullable();
            Map(x => x.DataCriacao)
                .Not.Nullable();
            Map(x => x.DataDelecao)
                .Nullable();
            Map(x => x.DataConclusao)
                .Nullable();
            Map(x => x.UsuarioDelecaoId)
                .Nullable();
            Map(x => x.IsDeletado)
                .Default("0")
                .Not.Nullable();
            Version(x => x.Versao);
            Where($"{nameof(Atividade.IsDeletado)} = 0");
        }
    }
}
