using FluentNHibernate.Mapping;
using NHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class GerenteProjetoMap : ClassMap<GerenteProjeto>
    {
        public GerenteProjetoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.EntidadeGerente)
                .CustomType<EnumStringType<TipoEntidade>>()
                .Not.Nullable();
            Map(x => x.EntidadeId)
                .Not.Nullable();
            References(x => x.Projeto)
                .Column("ProjetoId")
                .Not.Nullable()
                .ForeignKey("FK_Projeto_GerenteProjeto");
            Version(x => x.Versao);
        }
    }
}
