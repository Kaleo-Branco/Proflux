using OrgaSys.Server.Core.Domain.ValueObject;
using OrgaSys.Server.Core.Entidade.Sistema;
using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class ConfiguracaoService : IConfiguracaoService
    {
        private readonly IConfiguracaoRepository _configuracaoRepository;

        public ConfiguracaoService(IConfiguracaoRepository configuracaoRepository)
        {
            _configuracaoRepository = configuracaoRepository;
        }

        public T ObterConfiguracao<T>(string chave, int empresaId)
        {
            if (string.IsNullOrWhiteSpace(chave))
                return default!;

            var config = _configuracaoRepository.ObterConfiguracao(chave, empresaId);

            if (config == null)
                throw new FactoringException("Configuração não encontrada!");

            return ConvertConfigValue<T>(config);
        }

        public IList<ConfiguracaoModel> ObterConfiguracoesPorEmpresaId(int empresaId)
        {
            var configs = _configuracaoRepository.ObterConfiguracoesPorEmpresaId(empresaId);

            return configs.Select(c => new ConfiguracaoModel
            {
                Id = c.Id,
                Descricao = c.Descricao,
                TipoCampo = c.TipoCampo.ToString(),
                Valor = ConvertConfigValueAsObject(c),
                TipoConfig = c.TipoConfig.ToString()
            }).ToList();
        }

        public void Salvar(IList<ConfiguracaoModel> configuracoes, int empresaId)
        {
            if (configuracoes == null) return;

            foreach (var cfgModel in configuracoes)
            {
                if (cfgModel == null || cfgModel.Id <= 0)
                    throw new FactoringException($"Configuração inválida.");

                var entidade = _configuracaoRepository.ObterPorId(cfgModel.Id, false);
                if (entidade == null)
                    throw new FactoringException($"Configuração não encontrada.");

                if (entidade.EmpresaId != empresaId)
                    throw new FactoringException($"Configuração id {cfgModel.Id} não pertence à empresa {empresaId}.");

                string valorParaSalvar;
                var raw = cfgModel.Valor;

                try
                {
                    switch (entidade.TipoCampo)
                    {
                        case TipoCampoConfiguracao.JSON:
                            if (raw == null)
                                valorParaSalvar = string.Empty;
                            else if (raw is string sRaw)
                                valorParaSalvar = sRaw;
                            else
                                valorParaSalvar = JsonSerializer.Serialize(raw, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                            break;

                        case TipoCampoConfiguracao.STRING:
                        case TipoCampoConfiguracao.NONE:
                            valorParaSalvar = raw?.ToString() ?? string.Empty;
                            break;

                        case TipoCampoConfiguracao.INT:
                            {
                                var s = raw?.ToString() ?? string.Empty;
                                if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                                    valorParaSalvar = i.ToString(CultureInfo.InvariantCulture);
                                else
                                    throw new FactoringException($"Valor inválido para INT na configuração id {cfgModel.Id}: '{s}'");
                            }
                            break;

                        case TipoCampoConfiguracao.BOOL:
                            {
                                if (raw is bool b)
                                {
                                    valorParaSalvar = b ? "true" : "false";
                                }
                                else
                                {
                                    var s = (raw?.ToString() ?? string.Empty).Trim();
                                    if (string.Equals(s, "1", StringComparison.OrdinalIgnoreCase))
                                        valorParaSalvar = "true";
                                    else if (string.Equals(s, "0", StringComparison.OrdinalIgnoreCase))
                                        valorParaSalvar = "false";
                                    else if (bool.TryParse(s, out var parsedBool))
                                        valorParaSalvar = parsedBool ? "true" : "false";
                                    else
                                        throw new FactoringException($"Valor inválido para BOOL na configuração id {cfgModel.Id}: '{s}'");
                                }
                            }
                            break;

                        case TipoCampoConfiguracao.DECIMAL:
                            {
                                var s = raw?.ToString() ?? string.Empty;
                                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
                                    valorParaSalvar = d.ToString(CultureInfo.InvariantCulture);
                                else
                                    throw new FactoringException($"Valor inválido para DECIMAL na configuração id {cfgModel.Id}: '{s}'");
                            }
                            break;

                        default:
                            valorParaSalvar = raw?.ToString() ?? string.Empty;
                            break;
                    }
                }
                catch (FactoringException)
                {
                    throw new FactoringException("Erro ao salvar configurações!");
                }
                catch (Exception ex)
                {
                    throw new FactoringException($"Erro ao converter valor da configuração", ex);
                }

                entidade.Valor = valorParaSalvar;
                _configuracaoRepository.Salvar(entidade);
            }
        }

        public void AdicionarConfigsBancoNovo(int empresaId)
        {
            var query = new StringBuilder();
            var inicioInsert = " INSERT INTO Configuracao (Descricao, EmpresaId, TipoConfig, TipoCampo, Chave, Valor) VALUES ";
            query.AppendLine($"{inicioInsert} ('Servidor/Domínio do email.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.STRING.ToString()}', '{KeyConfiguracao.Chaves.Email.SMTP_SERVER}', '') ");
            query.AppendLine($"{inicioInsert} ('Porta do servidor/domínio do email.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.STRING.ToString()}', '{KeyConfiguracao.Chaves.Email.SMTP_PORT}', '') ");
            query.AppendLine($"{inicioInsert} ('Usuario de acesso ao servidor/domínio de email.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.STRING.ToString()}', '{KeyConfiguracao.Chaves.Email.SMTP_USER}', '') ");
            query.AppendLine($"{inicioInsert} ('Chave de acesso ao servidor/domínio de email.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.STRING.ToString()}', '{KeyConfiguracao.Chaves.Email.SMTP_PASS}', '') ");
            query.AppendLine($"{inicioInsert} ('A partir de qual email será enviado.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.STRING.ToString()}', '{KeyConfiguracao.Chaves.Email.FROM}', '') ");
            query.AppendLine($"{inicioInsert} ('Notificar o usuário quando a atividade for concluída.', {empresaId}, '{TipoConfig.Sistema.ToString()}', '{TipoCampoConfiguracao.BOOL.ToString()}', '{KeyConfiguracao.Chaves.Email.IsNotificarAtividadeConcluida}', 'true') ");

            _configuracaoRepository.AdicionarConfigsBancoNovo(query);
        }

        private static object? ConvertConfigValueAsObject(Configuracao? config)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.Valor))
                return null;

            var raw = config.Valor.Trim();

            try
            {
                switch (config.TipoCampo)
                {
                    case TipoCampoConfiguracao.JSON:
                        // desserializa JSON para object (JsonElement / dictionary / POCO dependendo do json)
                        return JsonSerializer.Deserialize<object>(raw, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    case TipoCampoConfiguracao.STRING:
                        return raw;
                    case TipoCampoConfiguracao.INT:
                        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                            return i;
                        return raw;
                    case TipoCampoConfiguracao.BOOL:
                        if (bool.TryParse(raw, out var b))
                            return b;
                        if (raw == "true") return true;
                        if (raw == "false") return false;
                        return raw;
                    case TipoCampoConfiguracao.DECIMAL:
                        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
                            return d;
                        return raw;
                    case TipoCampoConfiguracao.NONE:
                    default:
                        return raw;
                }
            }
            catch
            {
                return raw;
            }
        }

        private static T ConvertConfigValue<T>(Configuracao? config)
        {
            if (config == null || string.IsNullOrWhiteSpace(config.Valor))
            {
                return default!;
            }

            var raw = config.Valor.Trim();

            try
            {
                switch (config.TipoCampo)
                {
                    case TipoCampoConfiguracao.JSON:
                        return JsonSerializer.Deserialize<T>(raw, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        })!;
                    case TipoCampoConfiguracao.STRING:
                        if (typeof(T) == typeof(string))
                            return (T)(object)raw;
                        return (T)Convert.ChangeType(raw, typeof(T), CultureInfo.InvariantCulture);
                    case TipoCampoConfiguracao.INT:
                        if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i))
                            return (T)(object)i;
                        break;
                    case TipoCampoConfiguracao.BOOL:
                        if (bool.TryParse(raw, out var b))
                            return (T)(object)b;
                        if (raw == "1") return (T)(object)true;
                        if (raw == "0") return (T)(object)false;
                        break;
                    case TipoCampoConfiguracao.DECIMAL:
                        if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
                            return (T)(object)d;
                        break;
                    case TipoCampoConfiguracao.NONE:
                    default:
                        return (T)Convert.ChangeType(raw, typeof(T), CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                throw new FactoringException($"Could not convert configuration '{config.Chave}' (TipoCampo={config.TipoCampo}) to '{typeof(T).FullName}'. Raw value: '{raw}'", ex);
            }

            throw new FactoringException($"Configuration '{config.Chave}' (TipoCampo={config.TipoCampo}) could not be converted to '{typeof(T).FullName}'. Raw value: '{raw}'");
        }
    }
}
