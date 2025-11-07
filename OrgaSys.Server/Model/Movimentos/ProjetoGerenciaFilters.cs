using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Model.Movimentos
{
    public class ProjetoGerenciaFilters
    {
        public string? BuscarPor { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public TipoDataProjeto? TipoDataProjeto { get; set; }
        public SituacaoProjeto? SituacaoProjeto { get; set; }
    }
}