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
            Map(x => x.IsAtivo)
                .Not.Nullable()
                .Default("1");
            Map(x => x.IsGrupoSistema);
            References(x => x.Empresa)
                .LazyLoad()
                .Not.Nullable();
            Map(x => x.IsDeletado);
            Map(x => x.DataDelecao)
                .Nullable();
            Map(x => x.TipoGrupo)
                .CustomType<EnumStringType<TipoUsuario>>()
                .Not.Nullable()
                .Default("Usuario");
            Map(x => x.UsuarioResponsavelId)
                .Nullable();
            Where($"{nameof(Grupo.IsDeletado)} = 0");
        }
    }
}
