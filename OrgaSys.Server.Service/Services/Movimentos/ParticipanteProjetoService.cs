using NHibernate;
using OrgaSys.Server.Core.Domain.ValueObject;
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

        public void Salvar(int empresaId, int projetoId, ParticipanteProjeto participantes)
        {
            using (var transaction = _participanteProjetoRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _participanteProjetoRepository.Session.BeginTransaction())
            {
                try
                {
                    _participanteProjetoRepository.Salvar(participantes);
                    transaction?.Commit();
                }
                catch
                {
                    transaction?.Rollback();
                    throw new Exception("Erro ao salvar participantes do projeto.");
                }
            }
        }

        public void Excluir(ParticipanteProjeto participanteProjeto)
        {
            using (var transaction = _participanteProjetoRepository.Session.GetCurrentTransaction()?.IsActive == true ? null : _participanteProjetoRepository.Session.BeginTransaction())
            {
                try
                {
                    _participanteProjetoRepository.Excluir(participanteProjeto);
                    transaction?.Commit();
                }
                catch
                {
                    transaction?.Rollback();
                    throw new Exception("Erro ao excluir participantes do projeto.");
                }
            }
        }
    }
}
