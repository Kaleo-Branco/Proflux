using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public class EmailRepository : IEmailRepository
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _from;

        public EmailRepository(string smtpServer, int smtpPort, string smtpUser, string smtpPass, string from)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _smtpUser = smtpUser;
            _smtpPass = smtpPass;
            _from = from;
        }

        public async Task EnviarEmailAsync(string destinatario, string assunto, string corpo, bool isHtml = false)
        {
            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_from));
            message.To.Add(MailboxAddress.Parse(destinatario));
            message.Subject = assunto;
            message.Body = isHtml ? new TextPart("html") { Text = corpo } : new TextPart("plain") { Text = corpo };
            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpServer, _smtpPort, MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_smtpUser, _smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task EnviarSenhaTemporariaAsync(string destinatario, string senhaTemporaria)
        {
            string assunto = "Sua Senha Temporária - Proflux";
            string corpo = $"Olá!\n\nSua senha temporária de acesso é: {senhaTemporaria}\n\nPor favor, altere-a no primeiro acesso.";

            await EnviarEmailAsync(destinatario, assunto, corpo);
        }
    }
}
