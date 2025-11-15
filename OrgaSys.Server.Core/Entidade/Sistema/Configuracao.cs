using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Utility;

namespace OrgaSys.Server.Core.Entidade.Sistema
{
    public class Configuracao : EntidadeBase<int>
    {
        public virtual string Descricao { get; set; }
        public virtual int EmpresaId { get; set; }
        public virtual TipoCampoConfiguracao TipoCampo { get; set; }
        public virtual string Chave { get; set; }
        public virtual string Valor { get; set; }
        public virtual TipoConfig TipoConfig { get; set; }
    }
}
