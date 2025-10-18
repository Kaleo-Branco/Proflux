using OrgaSys.Server.Core.Entidade.Movimentos;

namespace OrgaSys.Server.Service.Services.Movimentos
{
    public interface IParticipanteProjetoService
    {
        IList<ParticipanteProjeto> GetParticipanteProjeto(int empresaId, int projetoId);
    }
}
