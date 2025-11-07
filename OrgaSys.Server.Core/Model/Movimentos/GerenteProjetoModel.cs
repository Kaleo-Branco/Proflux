using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class GerenteProjetoModel : EntidadeBase<int>
    {
        public int EmpresaId { get; set; }
        public string EntidadeGerente { get; set; }
        public int EntidadeId { get; set; }
        public int ProjetoId { get; set; }
        public string NomeEntidadeGerente { get; set; }
    }
}
