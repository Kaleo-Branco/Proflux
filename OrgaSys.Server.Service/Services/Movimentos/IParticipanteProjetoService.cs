using OrgaSys.Server.Core.Entidade.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IParticipanteProjetoService
    {
        void Salvar (int empresaId, int projetoId, ParticipanteProjeto participantes);
        IList<ParticipanteProjeto> GetParticipanteProjeto(int empresaId, int projetoId);
        void Excluir(ParticipanteProjeto participanteProjeto);
    }
}
