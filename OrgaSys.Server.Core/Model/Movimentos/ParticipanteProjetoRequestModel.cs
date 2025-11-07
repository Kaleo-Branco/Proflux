using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ParticipanteProjetoRequestModel
    {
        public IList<Participante> Participantes { get; set; }
    }

    public class Participante
    {
        public int EmpresaId { get; set; }
        public string TipoEntidade { get; set; }
        public int EntidadeId { get; set; }
        public int ProjetoId { get; set; }
    }
}
