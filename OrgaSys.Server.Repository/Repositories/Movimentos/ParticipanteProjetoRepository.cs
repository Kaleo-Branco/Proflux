using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public class ParticipanteProjetoRepository : NHibernateRepositorio<ParticipanteProjeto>, IParticipanteProjetoRepository
    {
        public ParticipanteProjetoRepository(ISessionProvider sessionProvider) : base(sessionProvider)
        {
        }
    }
}
