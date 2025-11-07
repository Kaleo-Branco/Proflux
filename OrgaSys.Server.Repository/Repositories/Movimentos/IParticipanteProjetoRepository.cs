using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Repositories.Infra;

namespace OrgaSys.Server.Repository.Repositories.Movimentos
{
    public interface IParticipanteProjetoRepository : IRepository<ParticipanteProjeto>
    {
        IList<ParticipanteProjeto> GetParticipanteProjeto(int empresaId, int projetoId);
    }
}
