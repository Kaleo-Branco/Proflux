using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Repository.Repositories.Infra;
using System.Text;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IConfiguracaoRepository : IRepository<Configuracao>
    {
        Configuracao? ObterConfiguracao(string chave, int empresaId);
        IList<Configuracao> ObterConfiguracoesPorEmpresaId(int empresaId);
        void AdicionarConfigsBancoNovo(StringBuilder query);
    }
}
