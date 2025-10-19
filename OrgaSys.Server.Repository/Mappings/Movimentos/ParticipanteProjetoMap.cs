using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Movimentos
{
    [TenantMapping]
    public class ParticipanteProjetoMap : ClassMap<ParticipanteProjeto>
    {
        public ParticipanteProjetoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            References(x => x.Projeto)
                .Column("ProjetoId")
                .Not.Nullable()
                .LazyLoad();
            Map(x => x.EmpresaId)
                .Not.Nullable();
            Map(x => x.EntidadeId)
                .Not.Nullable();
            Map(x => x.TipoEntidade)
                .Not.Nullable()
                .CustomType<EnumStringType<TipoEntidade>>();
            Version(x => x.Versao);
        }
    }
}
