using NHibernate;
using OrgaySys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    public interface IRepository<TEntity> where TEntity : IEntidadeBase
    {
        ISession Session { get; }
        TEntity ObterPorId(int id, bool isProxy = true);
    }
}
