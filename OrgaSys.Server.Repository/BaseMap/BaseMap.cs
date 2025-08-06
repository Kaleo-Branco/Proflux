using FluentNHibernate.Mapping;
using OrgaySys.Server.Core.Entidade.Utility;

public abstract class BaseMap<TEntity, TId> : ClassMap<TEntity> where TEntity : EntidadeBase<TId>
{
    public IdentityPart IdMap { get; set; }

    public BaseMap()
    {
        IdMap = (IdMap = Id((TEntity x) => x.Id));
        if (typeof(TId) == typeof(int))
        {
            IdMap.GeneratedBy.Identity();
        }
    }
}