using OrgaSys.Server.Repository.Repositories.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Service.Services.Sistema
{
    public class EmailService : IEmailService
    {
        private readonly IEmailRepository _emailRepository;

        public EmailService(IEmailRepository emailRepository)
        {
            _emailRepository = emailRepository;
        }

        public async Task EnviarSenhaTemporaria(string email, string senhaAleatoria)
        {
            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("O email não pode ser nulo ou vazio.", nameof(email));
            if (string.IsNullOrEmpty(senhaAleatoria))
                throw new ArgumentException("A senha aleatória não pode ser nula ou vazia.", nameof(senhaAleatoria));

            await _emailRepository.EnviarSenhaTemporariaAsync(email, senhaAleatoria);
        }
    }
}
