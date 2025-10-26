using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ParticipanteProjetoModel : EntidadeBase<int>
    {
        public int EmpresaId { get; set; }
        public string TipoEntidade { get; set; }
        public int EntidadeId { get; set; }
        public int ProjetoId { get; set; }
    }
}