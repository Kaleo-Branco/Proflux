using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Core.Model.Movimentos
{
    public class ProjetoFilterModel
    {
        public string? NomeProjeto { get; set; }
        public SituacaoProjeto SituacaoProjeto { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }

    }
}
