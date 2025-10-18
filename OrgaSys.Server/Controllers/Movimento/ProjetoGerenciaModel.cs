using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Movimentos;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Controllers.Movimento
{
    public class ProjetoGerenciaModel : EntidadeBase<int>
    {
        public string Titulo { get; set; }
        public string? Descricao { get; set; }
        public string Situacao { get; set; }
        public string SituacaoDescricao { get; set; }
        public int QtdeParticipantesProjetos { get; set; }
        public int Progresso { get; set; }
        public int SomaPontuacao { get; set; }
        public int PrazoDecorrido { get; set; }
    }
}
