using OrgaSys.Server.Core.Domain.ValueObject;

namespace OrgaSys.Server.Model.Movimentos
{
    public class AtividadeFilterModel
    {
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public SituacaoAtividade? SituacaoAtividade { get; set; }
        public TipoDataGerencia? TipoDataAtividade { get; set; }
        public bool IsMostrarApenasSemUsuario { get; set; }
        public int? UsuarioResponsavelId { get; set; }
    }
}
