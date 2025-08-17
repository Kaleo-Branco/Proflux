using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class GrupoRepository : NHibernateRepositorio<Grupo>, IGrupoRepository
    {
        public GrupoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }

        public Grupo GetGrupobyId(int id, bool isProxy = true)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    return isProxy ? session.Get<Grupo>(id) : session.Load<Grupo>(id);
                }
                catch
                {
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoObterGrupo);
                }
            }
        }

        public IList<Grupo> GetAllGrupos(int empresaId)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    return session.Query<Grupo>()
                              .Where(g => g.Empresa.Id == empresaId)
                              .ToList();
                }
                catch
                {
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoObterGrupo);
                }
            }
        }

        public void Create(Grupo grupo)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.Save(grupo);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoCriar);
                }
            }
        }

        public void Update(Grupo grupo)
        {
            using (var session = SessionFactoryContainer.Current.GetByName("default").OpenSession())
            using (var transaction = session.BeginTransaction())
            {
                try
                {
                    session.Update(grupo);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw new FactoringException(KeyMessages.Grupo.GrupoErroAoAtualizar);
                }
            }
        }
    }
}
