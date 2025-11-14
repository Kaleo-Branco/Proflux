using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Repository.Repositories.Infra;
using System.Text;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class ConfiguracaoRepository : NHibernateRepositorio<Configuracao>, IConfiguracaoRepository
    {
        public ConfiguracaoRepository(ISessionProvider sessionProvider) : base(sessionProvider) 
        {
        }
        public Configuracao? ObterConfiguracao(string chave, int empresaId)
        {
            return Session.Query<Configuracao>()
                .FirstOrDefault(c => c.EmpresaId == empresaId && c.Chave == chave);
        }

        public IList<Configuracao> ObterConfiguracoesPorEmpresaId(int empresaId)
        {
            return Session.Query<Configuracao>()
                .Where(c => c.EmpresaId == empresaId)
                .ToList();
        }

        public void AdicionarConfigsBancoNovo(StringBuilder query)
        {
            Session.CreateSQLQuery(query.ToString()).ExecuteUpdate();
        }
    }
}
