using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;
using System.Text.Json.Serialization;

namespace OrgaSys.Server.Core.Entidade.Movimentos
{
    public class ParticipanteProjeto : EntidadeBase<int>
    {
        public virtual int EmpresaId { get; set; }
        public virtual TipoEntidade TipoEntidade { get; set; }
        public virtual int EntidadeId { get; set; }
        [JsonIgnore]
        public virtual Projeto Projeto { get; set; }
        public virtual int Versao { get; set; }
    }
}
