using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class GerenteProjetoListModel : EntidadeBase<int>
    {
        public int EmpresaId { get; set; }
        public TipoEntidade EntidadeGerente { get; set; }
        public int EntidadeId { get; set; }
    }
}
