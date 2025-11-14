using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Model.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public interface IConfiguracaoService
    {
        /// <summary>
        /// Obtém a configuração pela chave e já a retorna convertida para o tipo solicitado.
        /// </summary>
        T ObterConfiguracao<T>(string chave, int empresaId);
        /// <summary>
        /// Obtém a configuração pelo id da empresa e retonar a entidade Configuracao.
        /// </summary>
        IList<ConfiguracaoModel> ObterConfiguracoesPorEmpresaId(int empresaId);
        /// <summary>
        /// Salvas as configurações convertence seus valores para salvar corretamente no banco de dados.
        /// </summary>
        void Salvar(IList<ConfiguracaoModel> configuracoes, int empresaId);
        void AdicionarConfigsBancoNovo(int empresaId);
    }
}
