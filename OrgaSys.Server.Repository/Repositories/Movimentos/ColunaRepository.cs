using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ColunaRepository : NHibernateRepositorio<Coluna>, IColunaRepository
    {
        public ColunaRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }
    }
}
