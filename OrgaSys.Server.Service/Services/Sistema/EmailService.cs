using OrgaSys.Server.Core.Infra;
using OrgaSys.Server.Core.Model.Sistema;
using OrgaSys.Server.Repository.Repositories.Sistema;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class EmailService : IEmailService
    {
        private readonly IEmailRepository _emailRepository;
        private readonly IConfiguracaoService _configuracaoService;

        public EmailService(IEmailRepository emailRepository, IConfiguracaoService configuracaoService)
        {
            _emailRepository = emailRepository;
            _configuracaoService = configuracaoService;
        }

        public async Task EnviarSenhaTemporaria(string email, string senhaAleatoria)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("O email não pode ser nulo ou vazio.", nameof(email));

            if (string.IsNullOrEmpty(senhaAleatoria))
                throw new ArgumentException("A senha aleatória não pode ser nula ou vazia.", nameof(senhaAleatoria));

            await _emailRepository.EnviarSenhaTemporariaAsync(email, senhaAleatoria);
        }

        public async Task EnviarEmail(string destinatario, string assunto, string corpo, bool isHtml = false)
        {
            if (string.IsNullOrEmpty(destinatario))
                throw new ArgumentException("O destinatário não pode ser nulo ou vazio.", nameof(destinatario));

            if (!destinatario.ValidaEmail())
                throw new ArgumentException("O email destinatário é válido.", nameof(destinatario));

            if (string.IsNullOrEmpty(assunto))
                throw new ArgumentException("O assunto não pode ser nulo ou vazio.", nameof(assunto));

            if (string.IsNullOrEmpty(corpo))
                throw new ArgumentException("O corpo do email não pode ser nulo ou vazio.", nameof(corpo));

            await _emailRepository.EnviarEmailAsync(destinatario, assunto, corpo, isHtml);
        }

        public async Task EnviarCodigoConfirmacaoSenha(string email, int codigo)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("O email não pode ser nulo ou vazio.", nameof(email));

            if (codigo < 0)
                throw new ArgumentException("O código não pode ser nulo ou vazio.", nameof(codigo));

            string assunto = "Código de Confirmação de Senha";
            string corpo = $"Olá!\n\nSeu código de confirmação de senha é: {codigo.ToString()}\n\nEsse código é válido por 15 minutos.";

            await _emailRepository.EnviarEmailAsync(email, assunto, corpo);
        }

        public async Task NotificarAtividadeConcluida(string email, string mensagem, int empresaId)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("O email não pode ser nulo ou vazio.", nameof(email));

            if (string.IsNullOrEmpty(mensagem))
                throw new ArgumentException("A mensagem não pode ser nula ou vazia.", nameof(mensagem));

            string assunto = "Notificação de Atividade Concluída";
            string corpo = $"Olá!\n\nA atividade foi concluída com sucesso.\n\n{mensagem}\n\nAtenciosamente,\nEquipe PROFLUX.";

            EmailConfiguracaoModel emailConfiguracao = new EmailConfiguracaoModel();

            emailConfiguracao.SmtpServer = _configuracaoService.ObterConfiguracao<string>(KeyConfiguracao.Chaves.Email.SMTP_SERVER, empresaId);
            emailConfiguracao.SmtpPort = _configuracaoService.ObterConfiguracao<int>(KeyConfiguracao.Chaves.Email.SMTP_PORT, empresaId);
            emailConfiguracao.SmtpUser = _configuracaoService.ObterConfiguracao<string>(KeyConfiguracao.Chaves.Email.SMTP_USER, empresaId);
            emailConfiguracao.SmtpPass = _configuracaoService.ObterConfiguracao<string>(KeyConfiguracao.Chaves.Email.SMTP_PASS, empresaId);
            emailConfiguracao.From = _configuracaoService.ObterConfiguracao<string>(KeyConfiguracao.Chaves.Email.FROM, empresaId);

            await _emailRepository.EnviarEmailComConfiguracaoEmpresa(email, assunto, corpo, emailConfiguracao);
        }
    }
}
