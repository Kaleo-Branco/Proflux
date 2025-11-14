using OrgaSys.Server.Core.Model.Sistema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrgaSys.Server.Repository.Repositories.Sistema
{
    public interface IEmailRepository
    {
        Task EnviarSenhaTemporariaAsync(string destinatario, string senhaTemporaria);
        Task EnviarEmailAsync(string destinatario, string assunto, string corpo, bool isHtml = false);
        Task EnviarEmailComConfiguracaoEmpresa(string destinatario, string assunto, string corpo, EmailConfiguracaoModel emailConfig, bool isHtml = false);

    }
}
