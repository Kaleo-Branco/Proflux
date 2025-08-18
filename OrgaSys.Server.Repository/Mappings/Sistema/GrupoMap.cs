using FluentNHibernate.Mapping;
using NHibernate.Type;
using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;

namespace OrgaSys.Server.Repository.Mappings.Sistema
{
    [DefaultMapping]
    public class GrupoMap : ClassMap<Grupo>
    {
        public GrupoMap()
        {
            Id(x => x.Id)
                .GeneratedBy.Identity();
            Map(x => x.Nome)
                .Length(100)
                .Not.Nullable();
            HasMany(x => x.Permissoes)
                .Inverse()
                .LazyLoad();
            Map(x => x.IsAtivo);
            Map(x => x.IsGrupoSistema);
            References(x => x.Empresa)
                .LazyLoad()
                .Not.Nullable();
            Map(x => x.IsDeletado);
            Map(x => x.DataDelecao)
                .Nullable()
                .Not.Insert();
            Map(x => x.TipoGrupo)
                .CustomType<EnumStringType<TipoUsuario>>()
                .Not.Nullable()
                .Default("Usuario");
            Where($"{nameof(Grupo.IsDeletado)} = 0");
        }
    }
}
