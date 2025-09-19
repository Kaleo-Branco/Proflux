using NHibernate;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Repository.Repositories.Infra
{
    public interface IRepository<TEntity> where TEntity : IEntidadeBase
    {
        ISession Session { get; }
        void Salvar(TEntity entidade);

        void Salvar(IEnumerable<TEntity> entidades);

        void Excluir(TEntity entidade);

        void Excluir(IEnumerable<TEntity> entidades);

        TEntity ObterPorId(object id, bool isProxy = true);
    }
}
