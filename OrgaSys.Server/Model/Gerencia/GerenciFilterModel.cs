using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Model.Gerencia
{
    public class GerenciFilterModel
    {
        public string? BuscarPor { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public TipoDataGerencia TipoDataGerencia { get; set; }
        public bool IsApenasGerenciados { get; set; }
        public int? ProjetoId { get; set; }
    }
}
