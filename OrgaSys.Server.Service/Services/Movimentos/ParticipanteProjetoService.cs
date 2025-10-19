using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Repository.Repositories.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public class ParticipanteProjetoService : IParticipanteProjetoService
    {
        private readonly IParticipanteProjetoRepository _participanteProjetoRepository;

        public ParticipanteProjetoService(IParticipanteProjetoRepository participanteProjetoRepository)
        {
            _participanteProjetoRepository = participanteProjetoRepository;
        }

        public IList<ParticipanteProjeto> GetParticipanteProjeto(int empresaId, int projetoId)
        {
            return _participanteProjetoRepository.GetParticipanteProjeto(empresaId, projetoId);
        }
    }
}
